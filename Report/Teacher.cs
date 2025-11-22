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
using Guna.Charts.WinForms;
using System.Configuration;

namespace Report
{
    public partial class Teacher : Form
    {
        private bool isLoggingOut = false;
        public Teacher()
        {
            InitializeComponent();
            // Set form properties to match Main.cs
            this.WindowState = FormWindowState.Normal;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1174, 679);
            this.MaximizeBox = false;
            this.Text = "Teacher Dashboard - Liberty Educational Complex";
            
            // Ensure proper positioning after initialization
            this.Load += (sender, e) => {
                EnsureProperPositioning();
            };
            
            // Wire up the logout button event
            this.btnlogout.Click += new EventHandler(btnlogout_Click_1);
            
            // Wire up chart functionality
            InitializeChartControls();
        }

        private void InitializeChartControls()
        {
            // Wire up combo box change events
            if (B1term != null)
                B1term.SelectedIndexChanged += B1term_SelectedIndexChanged;
            
            if (B1year != null)
                B1year.SelectedIndexChanged += B1year_SelectedIndexChanged;

            // Basic 2 controls
            if (B2term != null)
                B2term.SelectedIndexChanged += B2term_SelectedIndexChanged;

            if (B2year != null)
                B2year.SelectedIndexChanged += B2year_SelectedIndexChanged;

            // Basic 3 controls
            if (B3term != null)
                B3term.SelectedIndexChanged += B3term_SelectedIndexChanged;

            if (B3year != null)
                B3year.SelectedIndexChanged += B3year_SelectedIndexChanged;

            // Basic 4 controls
            if (B4term != null)
                B4term.SelectedIndexChanged += B4term_SelectedIndexChanged;

            if (B4year != null)
                B4year.SelectedIndexChanged += B4year_SelectedIndexChanged;

            // Basic 5 controls
            if (B5term != null)
                B5term.SelectedIndexChanged += B5term_SelectedIndexChanged;

            if (B5year != null)
                B5year.SelectedIndexChanged += B5year_SelectedIndexChanged;

            // Basic 6 controls
            if (B6term != null)
                B6term.SelectedIndexChanged += B6term_SelectedIndexChanged;

            if (B6year != null)
                B6year.SelectedIndexChanged += B6year_SelectedIndexChanged;

            // KG1 controls
            if (KG1term != null)
                KG1term.SelectedIndexChanged += KG1term_SelectedIndexChanged;

            if (KG1year != null)
                KG1year.SelectedIndexChanged += KG1year_SelectedIndexChanged;

            // KG2 controls
            if (KG2term != null)
                KG2term.SelectedIndexChanged += KG2term_SelectedIndexChanged;

            if (KG2year != null)
                KG2year.SelectedIndexChanged += KG2year_SelectedIndexChanged;
        }

        private void Teacher_Load(object sender, EventArgs e)
        {
            // Ensure proper form positioning and sizing
            EnsureProperPositioning();
            
            // Add any initialization code here
            MessageBox.Show("Welcome to Teacher Dashboard!", "Teacher Access", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            // Attempt to load only when both selections exist
            LoadChartData();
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

        private void B1term_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Reload only when both term and year are selected
            LoadChartData();
        }

        private void B1year_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Reload only when both term and year are selected
            LoadChartData();
        }

        private void LoadChartData()
        {
            try
            {
                // Get selected term and year (both required)
                string selectedTerm = B1term?.SelectedItem?.ToString();
                string selectedYear = B1year?.SelectedItem?.ToString();

                if (string.IsNullOrWhiteSpace(selectedTerm) || string.IsNullOrWhiteSpace(selectedYear))
                {
                    // Both selections are required; clear chart and return
                    ClearBs1Chart();
                    return;
                }

                // Load data from database
                var chartData = GetBasic1StudentData(selectedTerm, selectedYear);
                
                // Populate the chart
                PopulateBs1Chart(chartData, selectedTerm, selectedYear);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading chart data: {ex.Message}", "Chart Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== Basic 2 (Bs2Chart) =====================
        private void B2term_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataBasic2();
        }

        private void B2year_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataBasic2();
        }

        private void LoadChartDataBasic2()
        {
            try
            {
                string selectedTerm = B2term?.SelectedItem?.ToString();
                string selectedYear = B2year?.SelectedItem?.ToString();

                if (string.IsNullOrWhiteSpace(selectedTerm) || string.IsNullOrWhiteSpace(selectedYear))
                {
                    ClearBs2Chart();
                    return;
                }

                var chartData = GetBasic2StudentData(selectedTerm, selectedYear);
                PopulateBs2Chart(chartData, selectedTerm, selectedYear);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading Basic 2 chart data: {ex.Message}", "Chart Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== Basic 3 (Bs3Chart) =====================
        private void B3term_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataBasic3();
        }

        private void B3year_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataBasic3();
        }

        private void LoadChartDataBasic3()
        {
            try
            {
                string selectedTerm = B3term?.SelectedItem?.ToString();
                string selectedYear = B3year?.SelectedItem?.ToString();

                if (string.IsNullOrWhiteSpace(selectedTerm) || string.IsNullOrWhiteSpace(selectedYear))
                {
                    ClearBs3Chart();
                    return;
                }

                var chartData = GetBasic3StudentData(selectedTerm, selectedYear);
                PopulateBs3Chart(chartData, selectedTerm, selectedYear);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading Basic 3 chart data: {ex.Message}", "Chart Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== Basic 4 (Bs4Chart) =====================
        private void B4term_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataBasic4();
        }

        private void B4year_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataBasic4();
        }

        private void LoadChartDataBasic4()
        {
            try
            {
                string selectedTerm = B4term?.SelectedItem?.ToString();
                string selectedYear = B4year?.SelectedItem?.ToString();

                if (string.IsNullOrWhiteSpace(selectedTerm) || string.IsNullOrWhiteSpace(selectedYear))
                {
                    ClearBs4Chart();
                    return;
                }

                var chartData = GetBasic4StudentData(selectedTerm, selectedYear);
                PopulateBs4Chart(chartData, selectedTerm, selectedYear);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading Basic 4 chart data: {ex.Message}", "Chart Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== Basic 5 (Bs5Chart) =====================
        private void B5term_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataBasic5();
        }

        private void B5year_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataBasic5();
        }

        private void LoadChartDataBasic5()
        {
            try
            {
                string selectedTerm = B5term?.SelectedItem?.ToString();
                string selectedYear = B5year?.SelectedItem?.ToString();

                if (string.IsNullOrWhiteSpace(selectedTerm) || string.IsNullOrWhiteSpace(selectedYear))
                {
                    ClearBs5Chart();
                    return;
                }

                var chartData = GetBasic5StudentData(selectedTerm, selectedYear);
                PopulateBs5Chart(chartData, selectedTerm, selectedYear);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading Basic 5 chart data: {ex.Message}", "Chart Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== Basic 6 (Bs6Chart) =====================
        private void B6term_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataBasic6();
        }

        private void B6year_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataBasic6();
        }

        private void LoadChartDataBasic6()
        {
            try
            {
                string selectedTerm = B6term?.SelectedItem?.ToString();
                string selectedYear = B6year?.SelectedItem?.ToString();

                if (string.IsNullOrWhiteSpace(selectedTerm) || string.IsNullOrWhiteSpace(selectedYear))
                {
                    ClearBs6Chart();
                    return;
                }

                var chartData = GetBasic6StudentData(selectedTerm, selectedYear);
                PopulateBs6Chart(chartData, selectedTerm, selectedYear);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading Basic 6 chart data: {ex.Message}", "Chart Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== KG1 (KG1Chart) =====================
        private void KG1term_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataKG1();
        }

        private void KG1year_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataKG1();
        }

        private void LoadChartDataKG1()
        {
            try
            {
                string selectedTerm = KG1term?.SelectedItem?.ToString();
                string selectedYear = KG1year?.SelectedItem?.ToString();

                if (string.IsNullOrWhiteSpace(selectedTerm) || string.IsNullOrWhiteSpace(selectedYear))
                {
                    ClearKG1Chart();
                    return;
                }

                var chartData = GetKG1StudentData(selectedTerm, selectedYear);
                PopulateKG1Chart(chartData, selectedTerm, selectedYear);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading KG1 chart data: {ex.Message}", "Chart Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<ChartDataPoint> GetBasic1StudentData(string term, string year)
        {
            var chartData = new List<ChartDataPoint>();
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Query to get Basic 1 students with their total scores for the selected term and year
                string query = @"
                    SELECT 
                        StudentName,
                        SUM(TotalScore) as TotalSumScore
                    FROM StudentScores 
                    WHERE Class = 'Basic 1' 
                        AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                        AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                    GROUP BY StudentName
                    ORDER BY TotalSumScore DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Term", term?.Trim() ?? string.Empty);
                    command.Parameters.AddWithValue("@Year", year?.Trim() ?? string.Empty);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string studentName = reader["StudentName"].ToString();
                            decimal totalScore = Convert.ToDecimal(reader["TotalSumScore"]);
                            
                            chartData.Add(new ChartDataPoint
                            {
                                StudentName = studentName,
                                TotalScore = totalScore
                            });
                        }
                    }
                }
            }

            return chartData;
        }

        private List<ChartDataPoint> GetBasic2StudentData(string term, string year)
        {
            var chartData = new List<ChartDataPoint>();
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        StudentName,
                        SUM(TotalScore) as TotalSumScore
                    FROM StudentScores 
                    WHERE Class = 'Basic 2' 
                        AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                        AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                    GROUP BY StudentName
                    ORDER BY TotalSumScore DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Term", term?.Trim() ?? string.Empty);
                    command.Parameters.AddWithValue("@Year", year?.Trim() ?? string.Empty);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string studentName = reader["StudentName"].ToString();
                            decimal totalScore = Convert.ToDecimal(reader["TotalSumScore"]);
                            
                            chartData.Add(new ChartDataPoint
                            {
                                StudentName = studentName,
                                TotalScore = totalScore
                            });
                        }
                    }
                }
            }

            return chartData;
        }

        private List<ChartDataPoint> GetBasic3StudentData(string term, string year)
        {
            var chartData = new List<ChartDataPoint>();
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        StudentName,
                        SUM(TotalScore) as TotalSumScore
                    FROM StudentScores 
                    WHERE Class = 'Basic 3' 
                        AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                        AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                    GROUP BY StudentName
                    ORDER BY TotalSumScore DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Term", term?.Trim() ?? string.Empty);
                    command.Parameters.AddWithValue("@Year", year?.Trim() ?? string.Empty);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string studentName = reader["StudentName"].ToString();
                            decimal totalScore = Convert.ToDecimal(reader["TotalSumScore"]);
                            
                            chartData.Add(new ChartDataPoint
                            {
                                StudentName = studentName,
                                TotalScore = totalScore
                            });
                        }
                    }
                }
            }

            return chartData;
        }

        private List<ChartDataPoint> GetBasic4StudentData(string term, string year)
        {
            var chartData = new List<ChartDataPoint>();
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        StudentName,
                        SUM(TotalScore) as TotalSumScore
                    FROM StudentScores 
                    WHERE Class = 'Basic 4' 
                        AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                        AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                    GROUP BY StudentName
                    ORDER BY TotalSumScore DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Term", term?.Trim() ?? string.Empty);
                    command.Parameters.AddWithValue("@Year", year?.Trim() ?? string.Empty);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string studentName = reader["StudentName"].ToString();
                            decimal totalScore = Convert.ToDecimal(reader["TotalSumScore"]);
                            
                            chartData.Add(new ChartDataPoint
                            {
                                StudentName = studentName,
                                TotalScore = totalScore
                            });
                        }
                    }
                }
            }

            return chartData;
        }

        private List<ChartDataPoint> GetBasic5StudentData(string term, string year)
        {
            var chartData = new List<ChartDataPoint>();
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        StudentName,
                        SUM(TotalScore) as TotalSumScore
                    FROM StudentScores 
                    WHERE Class = 'Basic 5' 
                        AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                        AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                    GROUP BY StudentName
                    ORDER BY TotalSumScore DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Term", term?.Trim() ?? string.Empty);
                    command.Parameters.AddWithValue("@Year", year?.Trim() ?? string.Empty);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string studentName = reader["StudentName"].ToString();
                            decimal totalScore = Convert.ToDecimal(reader["TotalSumScore"]);
                            
                            chartData.Add(new ChartDataPoint
                            {
                                StudentName = studentName,
                                TotalScore = totalScore
                            });
                        }
                    }
                }
            }

            return chartData;
        }

        private List<ChartDataPoint> GetBasic6StudentData(string term, string year)
        {
            var chartData = new List<ChartDataPoint>();
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        StudentName,
                        SUM(TotalScore) as TotalSumScore
                    FROM StudentScores 
                    WHERE Class = 'Basic 6' 
                        AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                        AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                    GROUP BY StudentName
                    ORDER BY TotalSumScore DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Term", term?.Trim() ?? string.Empty);
                    command.Parameters.AddWithValue("@Year", year?.Trim() ?? string.Empty);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string studentName = reader["StudentName"].ToString();
                            decimal totalScore = Convert.ToDecimal(reader["TotalSumScore"]);
                            
                            chartData.Add(new ChartDataPoint
                            {
                                StudentName = studentName,
                                TotalScore = totalScore
                            });
                        }
                    }
                }
            }

            return chartData;
        }

        private List<ChartDataPoint> GetKG1StudentData(string term, string year)
        {
            var chartData = new List<ChartDataPoint>();
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        StudentName,
                        SUM(TotalScore) as TotalSumScore
                    FROM StudentScores 
                    WHERE Class = 'KG1' 
                        AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                        AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                    GROUP BY StudentName
                    ORDER BY TotalSumScore DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Term", term?.Trim() ?? string.Empty);
                    command.Parameters.AddWithValue("@Year", year?.Trim() ?? string.Empty);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string studentName = reader["StudentName"].ToString();
                            decimal totalScore = Convert.ToDecimal(reader["TotalSumScore"]);
                            
                            chartData.Add(new ChartDataPoint
                            {
                                StudentName = studentName,
                                TotalScore = totalScore
                            });
                        }
                    }
                }
            }

            return chartData;
        }

        private void PopulateBs1Chart(List<ChartDataPoint> data, string term, string year)
        {
            if (Bs1Chart == null)
                return;

            // Clear first
            Bs1Chart.Datasets.Clear();

            if (data.Count == 0)
            {
                // Nothing to plot; update title and refresh
                Bs1Chart.Title.Text = $"Basic 1 Student Performance - {term} {year}";
                Bs1Chart.Update();
                return;
            }

            // Create dataset for the chart
            var dataset = new Guna.Charts.WinForms.GunaBarDataset();
            dataset.Label = $"Basic 1 Performance - {term} {year}";
            dataset.DataPoints.Clear();

            // Add data points
            foreach (var point in data)
            {
                dataset.DataPoints.Add(point.StudentName, (double)point.TotalScore);
            }

            // Add dataset to chart
            Bs1Chart.Datasets.Add(dataset);

            // Configure chart appearance
            Bs1Chart.Title.Text = $"Basic 1 Student Performance - {term} {year}";
            
            // Refresh the chart
            Bs1Chart.Update();
        }

        private void PopulateBs2Chart(List<ChartDataPoint> data, string term, string year)
        {
            if (Bs2Chart == null)
                return;

            Bs2Chart.Datasets.Clear();

            if (data.Count == 0)
            {
                Bs2Chart.Title.Text = $"Basic 2 Student Performance - {term} {year}";
                Bs2Chart.Update();
                return;
            }

            var dataset = new Guna.Charts.WinForms.GunaBarDataset();
            dataset.Label = $"Basic 2 Performance - {term} {year}";
            dataset.DataPoints.Clear();

            foreach (var point in data)
            {
                dataset.DataPoints.Add(point.StudentName, (double)point.TotalScore);
            }

            Bs2Chart.Datasets.Add(dataset);
            Bs2Chart.Title.Text = $"Basic 2 Student Performance - {term} {year}";
            Bs2Chart.Update();
        }

        private void PopulateBs3Chart(List<ChartDataPoint> data, string term, string year)
        {
            if (Bs3Chart == null)
                return;

            Bs3Chart.Datasets.Clear();

            if (data.Count == 0)
            {
                Bs3Chart.Title.Text = $"Basic 3 Student Performance - {term} {year}";
                Bs3Chart.Update();
                return;
            }

            var dataset = new Guna.Charts.WinForms.GunaBarDataset();
            dataset.Label = $"Basic 3 Performance - {term} {year}";
            dataset.DataPoints.Clear();

            foreach (var point in data)
            {
                dataset.DataPoints.Add(point.StudentName, (double)point.TotalScore);
            }

            Bs3Chart.Datasets.Add(dataset);
            Bs3Chart.Title.Text = $"Basic 3 Student Performance - {term} {year}";
            Bs3Chart.Update();
        }

        private void PopulateBs4Chart(List<ChartDataPoint> data, string term, string year)
        {
            if (Bs4Chart == null)
                return;

            Bs4Chart.Datasets.Clear();

            if (data.Count == 0)
            {
                Bs4Chart.Title.Text = $"Basic 4 Student Performance - {term} {year}";
                Bs4Chart.Update();
                return;
            }

            var dataset = new Guna.Charts.WinForms.GunaBarDataset();
            dataset.Label = $"Basic 4 Performance - {term} {year}";
            dataset.DataPoints.Clear();

            foreach (var point in data)
            {
                dataset.DataPoints.Add(point.StudentName, (double)point.TotalScore);
            }

            Bs4Chart.Datasets.Add(dataset);
            Bs4Chart.Title.Text = $"Basic 4 Student Performance - {term} {year}";
            Bs4Chart.Update();
        }

        private void PopulateBs5Chart(List<ChartDataPoint> data, string term, string year)
        {
            if (Bs5Chart == null)
                return;

            Bs5Chart.Datasets.Clear();

            if (data.Count == 0)
            {
                Bs5Chart.Title.Text = $"Basic 5 Student Performance - {term} {year}";
                Bs5Chart.Update();
                return;
            }

            var dataset = new Guna.Charts.WinForms.GunaBarDataset();
            dataset.Label = $"Basic 5 Performance - {term} {year}";
            dataset.DataPoints.Clear();

            foreach (var point in data)
            {
                dataset.DataPoints.Add(point.StudentName, (double)point.TotalScore);
            }

            Bs5Chart.Datasets.Add(dataset);
            Bs5Chart.Title.Text = $"Basic 5 Student Performance - {term} {year}";
            Bs5Chart.Update();
        }

        private void PopulateBs6Chart(List<ChartDataPoint> data, string term, string year)
        {
            if (Bs6Chart == null)
                return;

            Bs6Chart.Datasets.Clear();

            if (data.Count == 0)
            {
                Bs6Chart.Title.Text = $"Basic 6 Student Performance - {term} {year}";
                Bs6Chart.Update();
                return;
            }

            var dataset = new Guna.Charts.WinForms.GunaBarDataset();
            dataset.Label = $"Basic 6 Performance - {term} {year}";
            dataset.DataPoints.Clear();

            foreach (var point in data)
            {
                dataset.DataPoints.Add(point.StudentName, (double)point.TotalScore);
            }

            Bs6Chart.Datasets.Add(dataset);
            Bs6Chart.Title.Text = $"Basic 6 Student Performance - {term} {year}";
            Bs6Chart.Update();
        }

        private void PopulateKG1Chart(List<ChartDataPoint> data, string term, string year)
        {
            if (KG1Chart == null)
                return;

            KG1Chart.Datasets.Clear();

            if (data.Count == 0)
            {
                KG1Chart.Title.Text = $"KG1 Student Performance - {term} {year}";
                KG1Chart.Update();
                return;
            }

            var dataset = new Guna.Charts.WinForms.GunaBarDataset();
            dataset.Label = $"KG1 Performance - {term} {year}";
            dataset.DataPoints.Clear();

            foreach (var point in data)
            {
                dataset.DataPoints.Add(point.StudentName, (double)point.TotalScore);
            }

            KG1Chart.Datasets.Add(dataset);
            KG1Chart.Title.Text = $"KG1 Student Performance - {term} {year}";
            KG1Chart.Update();
        }

        private void ClearBs1Chart()
        {
            if (Bs1Chart == null)
                return;
            Bs1Chart.Datasets.Clear();
            Bs1Chart.Title.Text = "Basic 1 Student Performance";
            Bs1Chart.Update();
        }

        private void ClearBs2Chart()
        {
            if (Bs2Chart == null)
                return;
            Bs2Chart.Datasets.Clear();
            Bs2Chart.Title.Text = "Basic 2 Student Performance";
            Bs2Chart.Update();
        }

        private void ClearBs3Chart()
        {
            if (Bs3Chart == null)
                return;
            Bs3Chart.Datasets.Clear();
            Bs3Chart.Title.Text = "Basic 3 Student Performance";
            Bs3Chart.Update();
        }

        private void ClearBs4Chart()
        {
            if (Bs4Chart == null)
                return;
            Bs4Chart.Datasets.Clear();
            Bs4Chart.Title.Text = "Basic 4 Student Performance";
            Bs4Chart.Update();
        }

        private void ClearBs5Chart()
        {
            if (Bs5Chart == null)
                return;
            Bs5Chart.Datasets.Clear();
            Bs5Chart.Title.Text = "Basic 5 Student Performance";
            Bs5Chart.Update();
        }

        private void ClearBs6Chart()
        {
            if (Bs6Chart == null)
                return;
            Bs6Chart.Datasets.Clear();
            Bs6Chart.Title.Text = "Basic 6 Student Performance";
            Bs6Chart.Update();
        }

        private void ClearKG1Chart()
        {
            if (KG1Chart == null)
                return;
            KG1Chart.Datasets.Clear();
            KG1Chart.Title.Text = "KG1 Student Performance";
            KG1Chart.Update();
        }

        // ===================== KG2 (KG2Chart) =====================
        private void KG2term_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataKG2();
        }

        private void KG2year_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadChartDataKG2();
        }

        private void LoadChartDataKG2()
        {
            try
            {
                string selectedTerm = KG2term?.SelectedItem?.ToString();
                string selectedYear = KG2year?.SelectedItem?.ToString();

                if (string.IsNullOrWhiteSpace(selectedTerm) || string.IsNullOrWhiteSpace(selectedYear))
                {
                    ClearKG2Chart();
                    return;
                }

                var chartData = GetKG2StudentData(selectedTerm, selectedYear);
                PopulateKG2Chart(chartData, selectedTerm, selectedYear);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading KG2 chart data: {ex.Message}", "Chart Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<ChartDataPoint> GetKG2StudentData(string term, string year)
        {
            var chartData = new List<ChartDataPoint>();
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        StudentName,
                        SUM(TotalScore) as TotalSumScore
                    FROM StudentScores 
                    WHERE Class = 'KG2' 
                        AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                        AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), ''))
                    GROUP BY StudentName
                    ORDER BY TotalSumScore DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Term", term?.Trim() ?? string.Empty);
                    command.Parameters.AddWithValue("@Year", year?.Trim() ?? string.Empty);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string studentName = reader["StudentName"].ToString();
                            decimal totalScore = Convert.ToDecimal(reader["TotalSumScore"]);
                            
                            chartData.Add(new ChartDataPoint
                            {
                                StudentName = studentName,
                                TotalScore = totalScore
                            });
                        }
                    }
                }
            }

            return chartData;
        }

        private void PopulateKG2Chart(List<ChartDataPoint> data, string term, string year)
        {
            if (KG2Chart == null)
                return;

            KG2Chart.Datasets.Clear();

            if (data.Count == 0)
            {
                KG2Chart.Title.Text = $"KG2 Student Performance - {term} {year}";
                KG2Chart.Update();
                return;
            }

            var dataset = new Guna.Charts.WinForms.GunaBarDataset();
            dataset.Label = $"KG2 Performance - {term} {year}";
            dataset.DataPoints.Clear();

            foreach (var point in data)
            {
                dataset.DataPoints.Add(point.StudentName, (double)point.TotalScore);
            }

            KG2Chart.Datasets.Add(dataset);
            KG2Chart.Title.Text = $"KG2 Student Performance - {term} {year}";
            KG2Chart.Update();
        }

        private void ClearKG2Chart()
        {
            if (KG2Chart == null)
                return;
            KG2Chart.Datasets.Clear();
            KG2Chart.Title.Text = "KG2 Student Performance";
            KG2Chart.Update();
        }

        // Data structure for chart data
        private class ChartDataPoint
        {
            public string StudentName { get; set; }
            public decimal TotalScore { get; set; }
        }

        // Logout button click event handler
       

        

        // You can add more methods here for teacher-specific functionality
        // For example, opening the Main form for report card management
        private void OpenMainForm()
        {
            Main mainForm = new Main();
            mainForm.Show();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            Main ma = new Main();
            ma.Show();
        }

        private void Teacher_Load_1(object sender, EventArgs e)
        {
            // Ensure proper form positioning and sizing
            EnsureProperPositioning();

            // Add any initialization code here
            MessageBox.Show("Welcome to Teacher Dashboard!", "Teacher Access", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Attempt to load only when both selections exist
            LoadChartData();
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

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
    }
}
