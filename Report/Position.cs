using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Report
{
    public partial class Position : Form
    {
        private readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

        public Position()
        {
            InitializeComponent();
            PopulateClassCombo();
            LoadData();
        }
        private void PopulateClassCombo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT DISTINCT Class FROM StudentSummary";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        ClassCombo.DataSource = dt;
                        ClassCombo.DisplayMember = "Class";
                        ClassCombo.ValueMember = "Class";
                        ClassCombo.SelectedIndex = -1; // No default selection
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error populating class combo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT SummaryID, StudentName, Class, Total, Position FROM StudentSummary";
                    string searchValue = txtSearch.Text.Trim();
                    bool hasSearch = !string.IsNullOrWhiteSpace(searchValue);
                    bool hasClassFilter = ClassCombo.SelectedIndex != -1;

                    if (hasSearch || hasClassFilter)
                    {
                        query += " WHERE ";
                        if (hasSearch)
                        {
                            query += "(StudentName LIKE @SearchValue OR Class LIKE @SearchValue OR Position LIKE @SearchValue)";
                            if (hasClassFilter)
                            {
                                query += " AND Class = @Class";
                            }
                        }
                        else if (hasClassFilter)
                        {
                            query += "Class = @Class";
                        }
                    }
                    query += " ORDER BY Class, Total DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (hasSearch)
                        {
                            cmd.Parameters.AddWithValue("@SearchValue", "%" + searchValue + "%");
                        }
                        if (hasClassFilter)
                        {
                            cmd.Parameters.AddWithValue("@Class", ClassCombo.Text);
                        }
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable table = new DataTable();
                        da.Fill(table);
                        dataGridView2.DataSource = table;

                        // Hide SummaryID column
                        dataGridView2.Columns["SummaryID"].Visible = false;

                        // Set column headers and widths
                        dataGridView2.Columns["StudentName"].HeaderText = "Student Name";
                        dataGridView2.Columns["Class"].HeaderText = "Class";
                        dataGridView2.Columns["Total"].HeaderText = "Total";
                        dataGridView2.Columns["Position"].HeaderText = "Position";

                        dataGridView2.Columns["StudentName"].Width = 150;
                        dataGridView2.Columns["Class"].Width = 100;
                        dataGridView2.Columns["Total"].Width = 100;
                        dataGridView2.Columns["Position"].Width = 100;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void Position_Load(object sender, EventArgs e)
        {

            //position form load
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand clearCmd = new SqlCommand("DELETE FROM StudentSummary", con))
                    {
                        clearCmd.ExecuteNonQuery();
                    }
                    string insertQuery = @"
                        INSERT INTO StudentSummary (StudentName, Class, Total)
                        SELECT StudentName, Class, SUM(TotalScore) as Total
                        FROM StudentScores
                        WHERE Term = @Term
                        GROUP BY StudentName, Class";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                    {
                        insertCmd.Parameters.AddWithValue("@Term", TermCombo?.Text ?? "1st Term");
                        insertCmd.ExecuteNonQuery();
                    }

                    string selectQuery = "SELECT SummaryID, Class, Total FROM StudentSummary ORDER BY Class, Total DESC";
                    DataTable summaryTable = new DataTable();
                    using (SqlCommand selectCmd = new SqlCommand(selectQuery, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(selectCmd);
                        da.Fill(summaryTable);
                    }

                    var groupedByClass = summaryTable.AsEnumerable()
                        .GroupBy(row => row.Field<string>("Class"))
                        .ToList();

                    foreach (var classGroup in groupedByClass)
                    {
                        int position = 1;
                        int rank = 1;
                        double prevScore = -1;
                        var sortedRows = classGroup.OrderByDescending(row => row.Field<double>("Total")).ToList();

                        foreach (var row in sortedRows)
                        {
                            double score = row.Field<double>("Total");
                            int summaryId = row.Field<int>("SummaryID");

                            if (score != prevScore)
                                rank = position;

                            string updateQuery = "UPDATE StudentSummary SET Position = @Position WHERE SummaryID = @SummaryID";
                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                            {
                                updateCmd.Parameters.AddWithValue("@Position", GetOrdinal(rank));
                                updateCmd.Parameters.AddWithValue("@SummaryID", summaryId);
                                updateCmd.ExecuteNonQuery();
                            }

                            prevScore = score;
                            position++;
                        }
                    }
                }
                LoadData();
                MessageBox.Show("Data refreshed and ranked successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int summaryId = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["SummaryID"].Value);
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string deleteQuery = "DELETE FROM StudentSummary WHERE SummaryID = @SummaryID";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@SummaryID", summaryId);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadData();
                MessageBox.Show("Record deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string GetOrdinal(int number)
        {
            if (number <= 0) return number.ToString();

            int rem = number % 100;
            if (rem >= 11 && rem <= 13) return number + "th";

            switch (number % 10)
            {
                case 1: return number + "st";
                case 2: return number + "nd";
                case 3: return number + "rd";
                default: return number + "th";
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void TermCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Rebuild summary for the selected term and reload the grid
            btnRefresh_Click(sender, e);
        }
    }
}
