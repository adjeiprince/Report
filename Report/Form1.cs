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
    public partial class Form1 : Form
    {
        private bool isExiting = false; // Flag to prevent multiple triggers
        private int fadeDirection = 1; // 1 for fading in, -1 for fading out
        private int fadeAlpha = 255;  // Starting alpha value (0-255)
        private Color baseLabelColor = Color.Black; // Base color for the label (modify as needed)

        public Form1()
        {
            InitializeComponent();

            // Ensure the label exists and is properly initialized
            if (lblLoginText == null)
            {
                MessageBox.Show("lblLoginText is not initialized. Ensure it exists in the designer.", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                // Set initial color with starting alpha
                lblLoginText.ForeColor = Color.FromArgb(fadeAlpha, baseLabelColor);
            }

            // Wire up the FormClosing event
            this.FormClosing += new FormClosingEventHandler(Form1_FormClosing);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Start the timer for fade effect
            timer1.Interval = 50; // Set interval to 50ms for smooth animation
            timer1.Tick += new EventHandler(timer1_Tick); // Ensure timer event is wired
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Update alpha value based on the current fade direction.
            // The '5' controls the speed of the fade.
            fadeAlpha += fadeDirection * 5;

            // Check for boundaries and reverse the fade direction.
            // The logic here is corrected to allow a full fade-out and fade-in cycle.
            if (fadeAlpha >= 255) // If the text is fully opaque...
            {
                fadeAlpha = 255; // Clamp the value to ensure it doesn't exceed 255.
                fadeDirection = -1; // ...start fading out.
            }
            else if (fadeAlpha <= 50) // If the text is at or below its minimum visibility...
            {
                fadeAlpha = 50; // Clamp the value to ensure it doesn't go below the minimum.
                fadeDirection = 1; // ...start fading in.
            }

            try
            {
                // Update the label's ForeColor with the new alpha value.
                // We use the baseLabelColor to ensure the hue remains constant.
                lblLoginText.ForeColor = Color.FromArgb(fadeAlpha, baseLabelColor);
            }
            catch (Exception ex)
            {
                // This is a safety measure. If for some reason the alpha value is invalid,
                // this will prevent a crash and log the error for debugging.
                System.Diagnostics.Debug.WriteLine($"Error in fade effect: {ex.Message}");
            }
        }

        // FormClosing event handler to show confirmation dialog
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // Skip if already exiting
                if (isExiting)
                {
                    e.Cancel = false;
                    return;
                }

                // Show confirmation dialog
                DialogResult result = MessageBox.Show("Do you want to quit the Application?", "Exit Application",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Set flag to prevent re-triggering
                    isExiting = true;
                    // Allow the form to close and terminate the application
                    e.Cancel = false;
                    // Force immediate application exit
                    Environment.Exit(0);
                }
                else
                {
                    // User chose No - cancel the form closing
                    e.Cancel = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during application exit: {ex.Message}", "Exit Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                // In case of error, allow the form to close
                e.Cancel = false;
            }
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input fields
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    MessageBox.Show("Please enter a username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUsername.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Please enter a password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                if (Rolecombo.SelectedItem == null)
                {
                    MessageBox.Show("Please select a role.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Rolecombo.Focus();
                    return;
                }

                // Use the local database connection string
                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Use parameterized query to prevent SQL injection
                    string query = "SELECT Username, Password, Role FROM LoginTable WHERE Username = @Username AND Password = @Password AND Role = @Role";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());
                        cmd.Parameters.AddWithValue("@Role", Rolecombo.SelectedItem.ToString());

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                // Login successful - check role and open appropriate form
                                string userRole = Rolecombo.SelectedItem.ToString();

                                if (userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                                {
                                    Admin adminForm = new Admin();
                                    adminForm.Show();
                                    this.Hide(); // Hide the login form
                                }
                                else if (userRole.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                                {
                                    Teacher teacherForm = new Teacher();
                                    teacherForm.Show();
                                    this.Hide(); // Hide the login form
                                }
                                else
                                {
                                    MessageBox.Show("Invalid role selected.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Invalid Username, Password, or Role. Please check your credentials.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtPassword.Clear();
                                txtPassword.Focus();
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                // Clear all textboxes
                txtUsername.Clear();
                txtPassword.Clear();
                Rolecombo.SelectedIndex = -1; // Reset role selection

                // Notify user (optional)
                MessageBox.Show("Form has been reset.", "Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Handle any unexpected errors
                MessageBox.Show($"An error occurred while resetting: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CheckBoxLog_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle the PasswordChar property based on the CheckBox state
            if (CheckBoxLog.Checked)
            {
                txtPassword.PasswordChar = '\0'; // Show password
            }
            else
            {
                txtPassword.PasswordChar = '●'; // Mask password
            }
        }
    }
}