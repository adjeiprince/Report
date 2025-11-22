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
    public partial class View_Students : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";
        private bool isNavigatingBack = false; // Flag to prevent multiple triggers
        public View_Students()
        {
            InitializeComponent();
            LoadStudentData();
        }

        private void LoadStudentData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT StudentName, Sex, Class, DOB, ParentCon FROM Student ORDER BY StudentName, Class";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                string studentName = selectedRow.Cells["StudentName"].Value?.ToString() ?? "";
                string studentClass = selectedRow.Cells["Class"].Value?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(studentName) || string.IsNullOrWhiteSpace(studentClass))
                {
                    MessageBox.Show("Invalid student data selected.", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        string deleteQuery = "DELETE FROM Student WHERE StudentName = @StudentName AND Class = @Class";

                        using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@StudentName", studentName);
                            cmd.Parameters.AddWithValue("@Class", studentClass);

                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Student deleted successfully!", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadStudentData(); // Refresh the grid

                                // Update counters in Admin form if it's open
                                UpdateAdminCounters();
                            }
                            else
                            {
                                MessageBox.Show("No student was deleted. Please try again.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting student: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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



        private void dataGridView1_CellClickOrContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
                {
                    DataGridViewRow selectedRow = dataGridView1.Rows[e.RowIndex];

                    // Use column names instead of relying on index
                    // Note: StudentID is no longer displayed in the grid, so we'll need to get it from the database
                    txtName.Text = selectedRow.Cells["StudentName"].Value?.ToString() ?? "";
                    Sexcombo.Text = selectedRow.Cells["Sex"].Value?.ToString() ?? "";
                    ClassCombo.Text = selectedRow.Cells["Class"].Value?.ToString() ?? "";
                    DateTimePicker1.Value = selectedRow.Cells["DOB"].Value != null && selectedRow.Cells["DOB"].Value != DBNull.Value
                        ? Convert.ToDateTime(selectedRow.Cells["DOB"].Value)
                        : DateTime.Now;
                    Contact.Text = selectedRow.Cells["ParentCon"].Value?.ToString() ?? "";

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

        private void View_Students_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'qqqDataSet.Student' table. You can move, or remove it, as needed.
            // this.studentTableAdapter.Fill(this.qqqDataSet.Student);


        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            // Check if the search box is not empty
            string searchValue = txtSearch.Text.Trim();

            // Define the connection string
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            // Define the search query (example: searches by FirstName, LastName, or StudentID)
            string searchQuery = "SELECT StudentName, Sex, Class, DOB, ParentCon " +
                                 "FROM Student " +
                                 "WHERE StudentName LIKE @SearchValue OR Sex LIKE @SearchValue OR Class LIKE @SearchValue " +
                                 "OR CONVERT(VARCHAR, DOB, 120) LIKE @SearchValue OR ParentCon LIKE @SearchValue";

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
                // Validate that a row is selected
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a row to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate input fields
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter a student name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(Sexcombo.Text))
                {
                    MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(ClassCombo.Text))
                {
                    MessageBox.Show("Please select a class.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

                // Get the original values from the selected row for the WHERE clause
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                string originalStudentName = selectedRow.Cells["StudentName"].Value?.ToString() ?? "";
                string originalClass = selectedRow.Cells["Class"].Value?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(originalStudentName) || string.IsNullOrWhiteSpace(originalClass))
                {
                    MessageBox.Show("Invalid student data selected.", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            // Update Student table
                            string updateStudentQuery = @"UPDATE Student 
                        SET StudentName = @NewStudentName, Sex = @Sex, Class = @NewClass, DOB = @DOB, ParentCon = @ParentCon 
                        WHERE StudentName = @OriginalStudentName AND Class = @OriginalClass";

                            using (SqlCommand cmd = new SqlCommand(updateStudentQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewStudentName", txtName.Text.Trim());
                                cmd.Parameters.AddWithValue("@Sex", Sexcombo.Text.Trim());
                                cmd.Parameters.AddWithValue("@NewClass", ClassCombo.Text.Trim());
                                cmd.Parameters.AddWithValue("@DOB", DateTimePicker1.Value);
                                cmd.Parameters.AddWithValue("@ParentCon", Contact.Text.Trim());
                                cmd.Parameters.AddWithValue("@OriginalStudentName", originalStudentName);
                                cmd.Parameters.AddWithValue("@OriginalClass", originalClass);

                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected == 0)
                                {
                                    throw new Exception("No record was updated in Student table.");
                                }
                            }

                            // Update StudentScores table for name/class changes
                            string updateScoresQuery = @"UPDATE StudentScores 
                        SET StudentName = @NewStudentName, Class = @NewClass 
                        WHERE StudentName = @OriginalStudentName AND Class = @OriginalClass";

                            using (SqlCommand cmd = new SqlCommand(updateScoresQuery, con, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NewStudentName", txtName.Text.Trim());
                                cmd.Parameters.AddWithValue("@NewClass", ClassCombo.Text.Trim());
                                cmd.Parameters.AddWithValue("@OriginalStudentName", originalStudentName);
                                cmd.Parameters.AddWithValue("@OriginalClass", originalClass);

                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show("Student updated successfully!", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadStudentData(); // Refresh the grid to show updated data
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Error updating student: {ex.Message}", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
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

        /// <summary>
        /// Updates a student name in both Student and StudentScores tables
        /// This method ensures data consistency across both tables
        /// </summary>
        /// <param name="oldStudentName">The current/existing student name</param>
        /// <param name="newStudentName">The new student name to set</param>
        /// <param name="className">The class of the student (optional, for validation)</param>
        /// <returns>True if update was successful, false otherwise</returns>
        private bool UpdateStudentNameInBothTables(string oldStudentName, string newStudentName, string className = null)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // First, verify the student exists in the Student table
                    string checkQuery = "SELECT COUNT(*) FROM Student WHERE StudentName = @OldStudentName";
                    if (!string.IsNullOrWhiteSpace(className))
                    {
                        checkQuery += " AND Class = @ClassName";
                    }

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@OldStudentName", oldStudentName);
                        if (!string.IsNullOrWhiteSpace(className))
                        {
                            checkCmd.Parameters.AddWithValue("@ClassName", className);
                        }

                        int studentExists = (int)checkCmd.ExecuteScalar();
                        if (studentExists == 0)
                        {
                            MessageBox.Show($"Student '{oldStudentName}' not found in the database.", "Student Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }

                    // Begin transaction to ensure both updates succeed or fail together
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            int studentRowsAffected = 0;
                            int studentScoresRowsAffected = 0;

                            // Step 1: Update the Student table
                            string updateStudentQuery = "UPDATE Student SET StudentName = @NewStudentName WHERE StudentName = @OldStudentName";
                            if (!string.IsNullOrWhiteSpace(className))
                            {
                                updateStudentQuery += " AND Class = @ClassName";
                            }

                            using (SqlCommand updateStudentCmd = new SqlCommand(updateStudentQuery, con, transaction))
                            {
                                updateStudentCmd.Parameters.AddWithValue("@NewStudentName", newStudentName);
                                updateStudentCmd.Parameters.AddWithValue("@OldStudentName", oldStudentName);
                                if (!string.IsNullOrWhiteSpace(className))
                                {
                                    updateStudentCmd.Parameters.AddWithValue("@ClassName", className);
                                }

                                studentRowsAffected = updateStudentCmd.ExecuteNonQuery();
                                if (studentRowsAffected == 0)
                                {
                                    throw new Exception("No records were updated in Student table.");
                                }
                            }

                            // Step 2: Update all matching records in StudentScores table
                            string updateStudentScoresQuery = "UPDATE StudentScores SET StudentName = @NewStudentName WHERE StudentName = @OldStudentName";
                            if (!string.IsNullOrWhiteSpace(className))
                            {
                                updateStudentScoresQuery += " AND Class = @ClassName";
                            }

                            using (SqlCommand updateStudentScoresCmd = new SqlCommand(updateStudentScoresQuery, con, transaction))
                            {
                                updateStudentScoresCmd.Parameters.AddWithValue("@NewStudentName", newStudentName);
                                updateStudentScoresCmd.Parameters.AddWithValue("@OldStudentName", oldStudentName);
                                if (!string.IsNullOrWhiteSpace(className))
                                {
                                    updateStudentScoresCmd.Parameters.AddWithValue("@ClassName", className);
                                }

                                studentScoresRowsAffected = updateStudentScoresCmd.ExecuteNonQuery();

                                // Log the update results
                                string message = $"Student name updated successfully!\n\n" +
                                               $"Student table: {studentRowsAffected} record(s) updated\n" +
                                               $"StudentScores table: {studentScoresRowsAffected} record(s) updated\n\n" +
                                               $"'{oldStudentName}' → '{newStudentName}'";

                                MessageBox.Show(message, "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            // Commit the transaction
                            transaction.Commit();

                            return true;
                        }
                        catch (Exception ex)
                        {
                            // Rollback the transaction on error
                            transaction.Rollback();
                            throw new Exception($"Error updating student name: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating student name: {ex.Message}", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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
