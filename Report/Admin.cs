using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace Report
{
    public partial class Admin : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";
        private bool isLoggingOut = false;
        private bool isNavigatingToView = false; // Flag to prevent multiple triggers
        public Admin()
        {
            InitializeComponent();
            // Set form properties to match Main.cs
            this.WindowState = FormWindowState.Normal;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1174, 679);
            this.MaximizeBox = false;
            this.Text = "Admin Dashboard - Liberty Educational Complex";

            // Ensure proper positioning after initialization
            this.Load += (sender, e) => {
                EnsureProperPositioning();
            };

            // Wire up the logout button event
            this.btnlogout.Click += new EventHandler(btnlogout_Click_1);

            // Wire up the student management button events
            this.btnAdd.Click += new EventHandler(btnAdd_Click);


            // Wire up the user management button events
            this.btnAdduser.Click += new EventHandler(btnAdduser_Click);
        }
        public void ResetFlags()
        {
            isLoggingOut = false;
            isNavigatingToView = false;
        }
        private void Admin_Load(object sender, EventArgs e)
        {
            // Ensure proper form positioning and sizing
            EnsureProperPositioning();

            // Ensure the counters table exists
            EnsureCountersTableExists();

            // Load and display counters
            LoadCounters();

            // Add any initialization code here
            MessageBox.Show("Welcome to Admin Dashboard!", "Admin Access", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void EnsureProperPositioning()
        {
            // Ensure proper form positioning and sizing
            this.WindowState = FormWindowState.Normal;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1174, 679);
            this.MaximizeBox = false;

            // Center the form on screen
            Rectangle screen = Screen.PrimaryScreen.WorkingArea;
            int x = (screen.Width - this.Width) / 2;
            int y = (screen.Height - this.Height) / 2;
            this.Location = new Point(x, y);
        }

        private void EnsureCountersTableExists()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Check if Counters table exists
                    string checkTableQuery = @"
                        SELECT COUNT(*) 
                        FROM INFORMATION_SCHEMA.TABLES 
                        WHERE TABLE_NAME = 'Counters'";

                    using (SqlCommand cmd = new SqlCommand(checkTableQuery, con))
                    {
                        int tableExists = (int)cmd.ExecuteScalar();

                        if (tableExists == 0)
                        {
                            // Create Counters table
                            string createTableQuery = @"
                                CREATE TABLE Counters (
                                    CounterID INT IDENTITY(1,1) PRIMARY KEY,
                                    CounterName NVARCHAR(50) NOT NULL UNIQUE,
                                    CounterValue INT NOT NULL DEFAULT 0
                                )";

                            using (SqlCommand createCmd = new SqlCommand(createTableQuery, con))
                            {
                                createCmd.ExecuteNonQuery();
                            }

                            // Insert default counter values
                            string insertQuery = @"
                                INSERT INTO Counters (CounterName, CounterValue) VALUES
                                ('ReportsPrinted', 0),
                                ('TotalStudents', 0),
                                ('TotalUsers', 0)";

                            using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                            {
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error ensuring Counters table exists: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCounters()
        {
            try
            {
                // Load report counter
                int reportsPrinted = GetCounterValue("ReportsPrinted");
                Reportlabel.Text = reportsPrinted.ToString();

                // Load student count
                int totalStudents = GetStudentCount();
                Totallabel.Text = totalStudents.ToString();

                // Load user count
                int totalUsers = GetUserCount();
                Userslabel.Text = totalUsers.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading counters: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetCounterValue(string counterName)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT CounterValue FROM Counters WHERE CounterName = @CounterName";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CounterName", counterName);
                        object result = cmd.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting counter value: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private void UpdateCounter(string counterName, int newValue)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE Counters SET CounterValue = @CounterValue WHERE CounterName = @CounterName";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CounterValue", newValue);
                        cmd.Parameters.AddWithValue("@CounterName", counterName);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating counter: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetStudentCount()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT COUNT(*) FROM Student";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting student count: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        private int GetUserCount()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT COUNT(*) FROM Admin";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting user count: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
        }

        // Public method to increment report counter (called from Main.cs)
        public static void IncrementReportCounter()
        {
            try
            {
                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE Counters SET CounterValue = CounterValue + 1 WHERE CounterName = 'ReportsPrinted'";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Silently handle error to avoid disrupting print functionality
                System.Diagnostics.Debug.WriteLine($"Error incrementing report counter: {ex.Message}");
            }
        }

        // Public method to refresh counters (called when returning to Admin form)
        public void RefreshCounters()
        {
            LoadCounters();
        }


        // Add Student button click event
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input fields
                if (string.IsNullOrWhiteSpace(txtName.Text.Trim()))
                {
                    MessageBox.Show("Please enter a student name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                if (Sexcombo.SelectedItem == null)
                {
                    MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Sexcombo.Focus();
                    return;
                }

                if (ClassCombo.SelectedItem == null)
                {
                    MessageBox.Show("Please select a class.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ClassCombo.Focus();
                    return;
                }

                // Additional validation for new fields
                DateTime dob = DateTimePicker1.Value;
                if (dob > DateTime.Now)
                {
                    MessageBox.Show("Date of birth cannot be in the future.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DateTimePicker1.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(Contact.Text.Trim()))
                {
                    MessageBox.Show("Please enter parent/guardian contact information.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Contact.Focus();
                    return;
                }

                // Optional: Validate contact format (e.g., phone number), but keeping simple for now
                // You can add regex validation if needed, e.g., for phone numbers

                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Check if student already exists (keeping original check; adjust if DOB should be part of uniqueness)
                    string checkQuery = "SELECT COUNT(*) FROM Student WHERE StudentName = @StudentName AND Class = @Class";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@StudentName", txtName.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@Class", ClassCombo.SelectedItem.ToString());

                        int existingCount = (int)checkCmd.ExecuteScalar();
                        if (existingCount > 0)
                        {
                            MessageBox.Show("This student already exists in the selected class.", "Duplicate Student", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Insert new student with additional fields
                    string insertQuery = "INSERT INTO Student (StudentName, Sex, Class, DOB, ParentCon) VALUES (@StudentName, @Sex, @Class, @DOB, @ParentCon)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                    {
                        insertCmd.Parameters.AddWithValue("@StudentName", txtName.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@Sex", Sexcombo.SelectedItem.ToString());
                        insertCmd.Parameters.AddWithValue("@Class", ClassCombo.SelectedItem.ToString());
                        insertCmd.Parameters.AddWithValue("@DOB", DateTimePicker1.Value);
                        insertCmd.Parameters.AddWithValue("@ParentCon", Contact.Text.Trim());

                        insertCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Student added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh counters after adding student
                LoadCounters();

                // Clear form fields
                txtName.Clear();
                Sexcombo.SelectedIndex = -1;
                ClassCombo.SelectedIndex = -1;
                DateTimePicker1.Value = DateTime.Now; // Reset to current date or set to a default like MinDate if preferred
                Contact.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding student: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // You can add more methods here for admin-specific functionality
        // For example, opening the Main form for report card management
        private void OpenMainForm()
        {
            Main mainForm = new Main();
            mainForm.Show();
        }

        private void btnlogout_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Skip if already processing logout
                if (isLoggingOut)
                    return;

                // Set flag to prevent re-triggering
                isLoggingOut = true;

                // Show confirmation dialog
                DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Create and show the login form
                    Form1 loginForm = new Form1();
                    loginForm.StartPosition = FormStartPosition.CenterScreen;
                    loginForm.WindowState = FormWindowState.Normal;
                    loginForm.Show();

                    // Hide the current admin form
                    this.Hide();
                }
                else
                {
                    // Reset flag if user cancels logout
                    isLoggingOut = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during logout: {ex.Message}", "Logout Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Reset flag in case of error
                isLoggingOut = false;
            }
        }

        private void Admin_Load_1(object sender, EventArgs e)
        {
            // Ensure proper form positioning and sizing
            EnsureProperPositioning();

            // Ensure the counters table exists
            EnsureCountersTableExists();

            // Load and display counters
            LoadCounters();

            // Add any initialization code here
            MessageBox.Show("Welcome to Admin Dashboard!", "Admin Access", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Refresh counters when form becomes active
            LoadCounters();

        }


        private void btnView_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Skip if already navigating
                if (isNavigatingToView)
                    return;

                // Set flag to prevent re-triggering
                isNavigatingToView = true;

                // Create and show the View_Students form
                View_Students su = new View_Students();
                su.StartPosition = FormStartPosition.CenterScreen;
                su.WindowState = FormWindowState.Normal;
                su.Show();

                // Hide the current Admin form
                this.Hide();

                // Reset flag after navigation
                isNavigatingToView = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening View Students: {ex.Message}", "Navigation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Reset flag in case of error
                isNavigatingToView = false;
            }

        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            Main ma = new Main();
            ma.Show();
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {

        }



        private void Userpage_Click(object sender, EventArgs e)
        {

        }

        // Add User button click event handler
        private void btnAdduser_Click(object sender, EventArgs e)
        {

        }

        private void btnViewuser_Click(object sender, EventArgs e)
        {
            try
            {
                // Skip if already navigating
                if (isNavigatingToView)
                    return;

                // Set flag to prevent re-triggering
                isNavigatingToView = true;

                // Create and show the View_Students form
                View_Students su = new View_Students();
                su.StartPosition = FormStartPosition.CenterScreen;
                su.WindowState = FormWindowState.Normal;
                su.Show();

                // Hide the current Admin form
                this.Hide();

                // Reset flag after navigation
                isNavigatingToView = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening View Students: {ex.Message}", "Navigation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Reset flag in case of error
                isNavigatingToView = false;
            }
        }

        private void btnAdduser_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validate input fields
                if (string.IsNullOrWhiteSpace(txtFullname.Text.Trim()))
                {
                    MessageBox.Show("Please fill out the form.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFullname.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtUsername.Text.Trim()))
                {
                    MessageBox.Show("Please enter a username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text.Trim()))
                {
                    MessageBox.Show("Please enter a password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtConfpass.Text.Trim()))
                {
                    MessageBox.Show("Please confirm the password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfpass.Focus();
                    return;
                }

                if (Rolecombo.SelectedItem == null)
                {
                    MessageBox.Show("Please select a role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Rolecombo.Focus();
                    return;
                }

                // Check if password and confirm password match
                if (txtPassword.Text.Trim() != txtConfpass.Text.Trim())
                {
                    MessageBox.Show("Password mismatched. Please ensure both passwords are identical.", "Password Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtConfpass.Clear();
                    txtPassword.Focus();
                    return;
                }

                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Start a transaction to ensure both operations succeed or fail together
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // Check if username already exists in Admin table
                            string checkAdminQuery = "SELECT COUNT(*) FROM Admin WHERE Username = @Username";
                            using (SqlCommand checkAdminCmd = new SqlCommand(checkAdminQuery, con, transaction))
                            {
                                checkAdminCmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());

                                int existingCount = (int)checkAdminCmd.ExecuteScalar();
                                if (existingCount > 0)
                                {
                                    MessageBox.Show("This username already exists. Please choose a different username.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    txtUsername.Clear();
                                    txtUsername.Focus();
                                    return;
                                }
                            }

                            // Check if username already exists in LoginTable
                            string checkLoginQuery = "SELECT COUNT(*) FROM LoginTable WHERE Username = @Username";
                            using (SqlCommand checkLoginCmd = new SqlCommand(checkLoginQuery, con, transaction))
                            {
                                checkLoginCmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());

                                int existingCount = (int)checkLoginCmd.ExecuteScalar();
                                if (existingCount > 0)
                                {
                                    MessageBox.Show("This username already exists in the login system. Please choose a different username.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    txtUsername.Clear();
                                    txtUsername.Focus();
                                    return;
                                }
                            }

                            // Insert new user into Admin table
                            string insertAdminQuery = "INSERT INTO Admin (Name, Username, Password, ConfPass, Role) VALUES (@Name, @Username, @Password, @ConfPass, @Role)";
                            using (SqlCommand insertAdminCmd = new SqlCommand(insertAdminQuery, con, transaction))
                            {
                                insertAdminCmd.Parameters.AddWithValue("@Name", txtFullname.Text.Trim());
                                insertAdminCmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                                insertAdminCmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());
                                insertAdminCmd.Parameters.AddWithValue("@ConfPass", txtConfpass.Text.Trim());
                                insertAdminCmd.Parameters.AddWithValue("@Role", Rolecombo.SelectedItem.ToString());

                                insertAdminCmd.ExecuteNonQuery();
                            }

                            // Insert login credentials into LoginTable
                            string insertLoginQuery = "INSERT INTO LoginTable (Username, Password, Role) VALUES (@Username, @Password, @Role)";
                            using (SqlCommand insertLoginCmd = new SqlCommand(insertLoginQuery, con, transaction))
                            {
                                insertLoginCmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                                insertLoginCmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());
                                insertLoginCmd.Parameters.AddWithValue("@Role", Rolecombo.SelectedItem.ToString());

                                insertLoginCmd.ExecuteNonQuery();
                            }

                            // Commit the transaction
                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            // Rollback the transaction if any error occurs
                            transaction.Rollback();
                            throw new Exception($"Transaction failed: {ex.Message}");
                        }
                    }
                }

                MessageBox.Show("User added successfully! The new user can now login with the provided credentials.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh counters after adding user
                LoadCounters();

                // Clear form fields
                txtFullname.Clear();
                txtUsername.Clear();
                txtPassword.Clear();
                txtConfpass.Clear();
                Rolecombo.SelectedIndex = -1;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding user: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewuser_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Skip if already navigating
                if (isNavigatingToView)
                    return;

                // Set flag to prevent re-triggering
                isNavigatingToView = true;

                // Create and show the View_Students form
                View_User su = new View_User();
                su.StartPosition = FormStartPosition.CenterScreen;
                su.WindowState = FormWindowState.Normal;
                su.Show();

                // Hide the current Admin form
                this.Hide();

                // Reset flag after navigation
                isNavigatingToView = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening View Students: {ex.Message}", "Navigation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Reset flag in case of error
                isNavigatingToView = false;
            }


        }

        private void btnViewper_Click(object sender, EventArgs e)
        {
            try
            {
                // Skip if already navigating
                if (isNavigatingToView)
                    return;

                // Set flag to prevent re-triggering
                isNavigatingToView = true;

                // Create and show the View_Students form
                View_Admin su = new View_Admin();
                su.StartPosition = FormStartPosition.CenterScreen;
                su.WindowState = FormWindowState.Normal;
                su.Show();

                // Hide the current Admin form
                this.Hide();

                // Reset flag after navigation
                isNavigatingToView = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening View Students: {ex.Message}", "Navigation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Reset flag in case of error
                isNavigatingToView = false;
            }
        }
    }
}