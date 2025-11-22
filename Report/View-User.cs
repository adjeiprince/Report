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

namespace Report
{
    public partial class View_User : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";
        private bool isNavigatingBack = false; // Flag to prevent multiple triggers

        public View_User()
        {
            InitializeComponent();
            LoadAdminData();
            SetupDataGridViewEvents();
            
        }


        private void LoadAdminData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string selectQuery = "SELECT Id, Name, Username, Password, ConfPass, Role FROM Admin";
                using (SqlDataAdapter da = new SqlDataAdapter(selectQuery, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    // Hide the Id column if needed
                    dataGridView1.Columns["Id"].Visible = false;
                }
            }
        }

        private void SetupDataGridViewEvents()
        {
            // Enable editing on the DataGridView
            dataGridView1.ReadOnly = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            
            // Add event handler for cell value changes
            dataGridView1.CellValueChanged += DataGridView1_CellValueChanged;
            dataGridView1.CellBeginEdit += DataGridView1_CellBeginEdit;
        }

        private void DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
            
            }
        }

        private void DataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            // Optional: Add validation or logging when editing begins
        }


        private void dataGridView1_CellClickOrContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
                {
                    DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                    txtFullname.Text = selectedRow.Cells["Name"].Value?.ToString() ?? "";
                    txtUsername.Text = selectedRow.Cells["Username"].Value?.ToString() ?? "";
                    txtPassword.Text = selectedRow.Cells["Password"].Value?.ToString() ?? "";
                    txtConfpass.Text = selectedRow.Cells["ConfPass"].Value?.ToString() ?? "";
                    Rolecombo.Text = selectedRow.Cells["Role"].Value?.ToString() ?? "";
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1_CellClickOrContentClick(sender, e);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1_CellClickOrContentClick(sender, e);
        }

     
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a row to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string Name = selectedRow.Cells["Name"].Value?.ToString() ?? "";
                string Username = selectedRow.Cells["Username"].Value?.ToString() ?? "";
                string Password = selectedRow.Cells["Password"].Value?.ToString() ?? "";
                string ConfPass = selectedRow.Cells["ConfPass"].Value?.ToString() ?? "";
                string Role = selectedRow.Cells["Role"].Value?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(ConfPass) || string.IsNullOrWhiteSpace(Role))
                {
                    MessageBox.Show("Invalid User data selected.", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this data?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string deleteQuery = "DELETE FROM Admin WHERE Name = @Name AND Username = @Username AND Password = @Password AND ConfPass = @ConfPass AND Role = @Role";

                        using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@Name", Name);
                            cmd.Parameters.AddWithValue("@Username", Username);
                            cmd.Parameters.AddWithValue("@Password", Password);
                            cmd.Parameters.AddWithValue("@ConfPass", ConfPass);
                            cmd.Parameters.AddWithValue("@Role", Role);

                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("User data deleted successfully!", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadAdminData(); // Refresh the grid
                                
                                // Update counters in Admin form if it's open
                                UpdateAdminCounters();
                            }
                            else
                            {
                                MessageBox.Show("No User was deleted. Please try again.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting User: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateAdminCounters()
        {
            try
            {
                // Find the Admin form and refresh its counters
                foreach (Form form in Application.OpenForms)
                {
                    if (form is Admin adminForm)
                    {
                        adminForm.RefreshCounters();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                // Silently handle error to avoid disrupting delete functionality
                System.Diagnostics.Debug.WriteLine($"Error updating admin counters: {ex.Message}");
            }
        }

        /**/

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Check if the search box is not empty
            string searchValue = txtSearch.Text.Trim();

            // If search is empty, reload original data
            if (string.IsNullOrWhiteSpace(searchValue))
            {
                LoadAdminData();
                return;
            }

            // Define the connection string
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            
            string searchQuery = "SELECT Name, Username, Password, ConfPass, Role " +
                                 "FROM Admin " +
                                 "WHERE Name LIKE @SearchValue OR Username LIKE @SearchValue OR Password LIKE @SearchValue OR ConfPass LIKE @SearchValue OR Role LIKE @SearchValue";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    // Open the connection
                    con.Open();

                    // Create and configure the command
                    using (SqlCommand cmd = new SqlCommand(searchQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@SearchValue", "%" + searchValue + "%");

                        // Execute the query and fill the results in a DataTable
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Display the results in the DataGridView
                        dataGridView1.DataSource = dt;
                        
                        // Reset change tracking for search results
                       
                    }
                }
                catch (Exception ex)
                {
                    // Handle any errors that occur
                    MessageBox.Show($"An error occurred while searching: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

       

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Please select a record to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get values from textboxes
                string Name = txtFullname.Text.Trim();
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();
                string confPass = txtConfpass.Text.Trim();
                string role = Rolecombo.Text.Trim();

                if (string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confPass) || string.IsNullOrEmpty(role))
                {
                    MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get the DataRow from the DataGridView's data source
                if (dataGridView1.DataSource is DataTable dataTable)
                {
                    int rowIndex = dataGridView1.CurrentRow.Index;
                    DataRow dataRow = dataTable.Rows[rowIndex];
                    int adminId = Convert.ToInt32(dataRow["Id"]); // Access Id from the DataTable

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string updateQuery = @"UPDATE Admin
                                   SET Name = @Name,
                                       Username = @Username,
                                       Password = @Password,
                                       ConfPass = @ConfPass,
                                       Role = @Role
                                   WHERE Id = @Id"; // Use Id for unique identification

                        using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@Id", adminId);
                            cmd.Parameters.AddWithValue("@Name", Name);
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.Parameters.AddWithValue("@Password", password);
                            cmd.Parameters.AddWithValue("@ConfPass", confPass);
                            cmd.Parameters.AddWithValue("@Role", role);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("User updated successfully!", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadAdminData(); // Refresh DataGridView
                            }
                            else
                            {
                                MessageBox.Show("Update failed. Please try again.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Data source is not a DataTable. Please ensure LoadAdminData() uses a DataTable.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void View_User_Load(object sender, EventArgs e)
        {

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            try
            {
                if (isNavigatingBack)
                    return;
                isNavigatingBack = true;
                Admin adminForm = null;
                foreach (Form form in Application.OpenForms)
                {
                    if (form is Admin)
                    {
                        adminForm = (Admin)form;
                        break;
                    }
                }

                if (adminForm == null)
                {
                    adminForm = new Admin();
                    adminForm.StartPosition = FormStartPosition.CenterScreen;
                    adminForm.WindowState = FormWindowState.Normal;
                }

                // Show the Admin form
                adminForm.Show();

                // Call the new method to reset flags
                adminForm.ResetFlags();

                // Hide the current View_Students form
                this.Hide();
                isNavigatingBack = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error navigating back: {ex.Message}", "Navigation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                isNavigatingBack = false;
            }
        }
    }
}
