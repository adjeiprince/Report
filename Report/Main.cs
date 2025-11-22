using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Drawing.Drawing2D;
using PdfSharp;
using System.IO;


namespace Report
{
    public partial class Main : Form
    {

        private PrintDocument printDocument = new PrintDocument();
        private PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();

        private string studentReport = string.Empty;
        // Inside the 'Main' class declaration
        // Add these variables to hold the list of students for printing
        private List<string> studentsToPrint = new List<string>();
        private int currentStudentIndex = 0;
        private string currentPrintingClass = string.Empty;
        public Main()
        {
            InitializeComponent();
            // Link the PrintPage event
            printDocument.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage_1);
            printPreviewDialog.Document = printDocument;
            //printPreviewControl1.Document = document;

        }
        //@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"
        private List<string> GetStudentsByClass(string className)
        {
            List<string> studentNames = new List<string>();
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Adjust the query to select student names for the specified class
                string query =
                    "SELECT DISTINCT StudentName FROM StudentScores WHERE Class = @ClassName " +
                    "AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), '')) " +
                    "AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), ''))";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ClassName", className);
                // Ensure we fetch only students who have results in the currently selected term/year
                string selectedTerm = GetCurrentTerm()?.Trim() ?? string.Empty;
                string selectedYear = GetCurrentYear()?.Trim() ?? string.Empty;
                command.Parameters.AddWithValue("@Term", selectedTerm);
                command.Parameters.AddWithValue("@Year", selectedYear);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            studentNames.Add(reader["StudentName"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error fetching students for class '{className}': {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return studentNames;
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

        private void btnZoomIn_Click(object sender, EventArgs e)
        {
            printPreviewControl1.Zoom += 0.1;
        }

        private void btnZoomOut_Click(object sender, EventArgs e)
        {
            if (printPreviewControl1.Zoom > 0.1)
                printPreviewControl1.Zoom -= 0.1;
        }
        private void Main_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;

            // Ensure tables exist
            EnsureStudentSummaryTableExists();
            EnsureDurationTableExists();
            //dataGridView1.DataSource = table;

            // Configure column headers
            ConfigureDataGridViewColumns();

            // Apply modern style
            ApplyModernDataGridViewStyle();
            // Load StudentScores data
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True");
            con.Open();
            SqlCommand cnn = new SqlCommand("SELECT StudentID, StudentName, Class, Subject, ClassScore, ExamScore, TotalScore, Position, Grades, Remarks FROM StudentScores", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

            // Configure column headers
            ConfigureDataGridViewColumns();

            // Load Duration data
            LoadDurationData();
        }
        private void ApplyModernDataGridViewStyle()
        {
            // Remove borders and set background
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.EnableHeadersVisualStyles = false;

            // Header style
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(128, 255, 255); // DodgerBlue
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Row style
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 224, 224); // Light gray
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView1.RowTemplate.Height = 28;

            // Grid color
            dataGridView1.GridColor = Color.LightGray;

            // Alternating row style
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);

            // Remove row headers
            dataGridView1.RowHeadersVisible = false;

            // Auto size columns
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Selection mode
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        private void EnsureStudentSummaryTableExists()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();

                    // Check if StudentSummary table exists
                    string checkTableQuery = @"
                        SELECT COUNT(*) 
                        FROM INFORMATION_SCHEMA.TABLES 
                        WHERE TABLE_NAME = 'StudentSummary'";

                    using (SqlCommand cmd = new SqlCommand(checkTableQuery, con))
                    {
                        int tableExists = (int)cmd.ExecuteScalar();

                        if (tableExists == 0)
                        {
                            // Create StudentSummary table
                            string createTableQuery = @"
                                CREATE TABLE StudentSummary (
                                    SummaryID INT IDENTITY(1,1) PRIMARY KEY,
                                    StudentName NVARCHAR(100) NOT NULL,
                                    Class NVARCHAR(50) NOT NULL,
                                    Total FLOAT NOT NULL,
                                    Position NVARCHAR(10) NULL
                                )";

                            using (SqlCommand createCmd = new SqlCommand(createTableQuery, con))
                            {
                                createCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error ensuring StudentSummary table exists: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureDurationTableExists()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();

                    // Check if Duration table exists
                    string checkTableQuery = @"
                        SELECT COUNT(*) 
                        FROM INFORMATION_SCHEMA.TABLES 
                        WHERE TABLE_NAME = 'Duration'";

                    using (SqlCommand cmd = new SqlCommand(checkTableQuery, con))
                    {
                        int tableExists = (int)cmd.ExecuteScalar();

                        if (tableExists == 0)
                        {
                            // Create Duration table
                            string createTableQuery = @"
                                CREATE TABLE Duration (
                                    DurationID INT IDENTITY(1,1) PRIMARY KEY,
                                    Term NVARCHAR(20) NOT NULL,
                                    Year NVARCHAR(4) NOT NULL,
                                    NextTermBegins DATE NULL,
                                    Promote NVARCHAR(20) NULL
                                )";

                            using (SqlCommand createCmd = new SqlCommand(createTableQuery, con))
                            {
                                createCmd.ExecuteNonQuery();
                            }

                            // Insert default data
                            string insertQuery = @"
                                INSERT INTO Duration (Term, Year, NextTermBegins, Promote) VALUES
                                ('1st Term', '2024', NULL, 'Basic 1'),
                                ('2nd Term', '2024', NULL, 'Basic 1'),
                                ('3rd Term', '2024', NULL, 'Basic 1'),
                                ('1st Term', '2025', NULL, 'Basic 1'),
                                ('2nd Term', '2025', NULL, 'Basic 1'),
                                ('3rd Term', '2025', NULL, 'Basic 1'),
                                ('1st Term', '2026', NULL, 'Basic 1'),
                                ('2nd Term', '2026', NULL, 'Basic 1'),
                                ('3rd Term', '2026', NULL, 'Basic 1'),
                                ('1st Term', '2027', NULL, 'Basic 1'),
                                ('2nd Term', '2027', NULL, 'Basic 1'),
                                ('3rd Term', '2027', NULL, 'Basic 1'),
                                ('1st Term', '2028', NULL, 'Basic 1'),
                                ('2nd Term', '2028', NULL, 'Basic 1'),
                                ('3rd Term', '2028', NULL, 'Basic 1'),
                                ('1st Term', '2029', NULL, 'Basic 1'),
                                ('2nd Term', '2029', NULL, 'Basic 1'),
                                ('3rd Term', '2029', NULL, 'Basic 1'),
                                ('1st Term', '2030', NULL, 'Basic 1'),
                                ('2nd Term', '2030', NULL, 'Basic 1'),
                                ('3rd Term', '2030', NULL, 'Basic 1')";

                            using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                            {
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Check if Promote column exists, if not add it
                            string checkColumnQuery = @"
                                SELECT COUNT(*) 
                                FROM INFORMATION_SCHEMA.COLUMNS 
                                WHERE TABLE_NAME = 'Duration' AND COLUMN_NAME = 'Promote'";

                            using (SqlCommand checkColCmd = new SqlCommand(checkColumnQuery, con))
                            {
                                int columnExists = (int)checkColCmd.ExecuteScalar();

                                if (columnExists == 0)
                                {
                                    // Add Promote column
                                    string alterTableQuery = "ALTER TABLE Duration ADD Promote NVARCHAR(20) NULL";
                                    using (SqlCommand alterCmd = new SqlCommand(alterTableQuery, con))
                                    {
                                        alterCmd.ExecuteNonQuery();
                                    }

                                    // Update existing records with default Promote value
                                    string updateQuery = "UPDATE Duration SET Promote = 'Basic 1' WHERE Promote IS NULL";
                                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                                    {
                                        updateCmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error ensuring Duration table exists: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public class StudentReportService
        {
            private readonly string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            public DataTable GetStudentScores(int studentId)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM StudentScores WHERE StudentID = @StudentID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@StudentID", studentId);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable studentScores = new DataTable();
                    adapter.Fill(studentScores);

                    return studentScores;
                }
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
                    ClassCombo.Text = selectedRow.Cells["Class"].Value?.ToString() ?? "";
                    Subject.Text = selectedRow.Cells["Subject"].Value?.ToString() ?? "";
                    txtClassScore.Text = selectedRow.Cells["ClassScore"].Value?.ToString() ?? "";
                    txtExam.Text = selectedRow.Cells["ExamScore"].Value?.ToString() ?? "";
                    txtTotal.Text = selectedRow.Cells["TotalScore"].Value?.ToString() ?? "";
                    txtPosition.Text = selectedRow.Cells["Position"].Value?.ToString() ?? "";
                    Grade.Text = selectedRow.Cells["Grades"].Value?.ToString() ?? "";
                    Remarks.Text = selectedRow.Cells["Remarks"].Value?.ToString() ?? "";

                    // Get StudentID from database based on the selected row data
                    GetStudentIDFromDatabase(txtName.Text, ClassCombo.Text, Subject.Text);

                    // Note: Termcombo, YearCombo, DateTimePicker1, and Promotecombo are NOT changed
                    // as per requirements - they should only be changed when user manually makes changes
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1_CellClickOrContentClick(sender, e);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1_CellClickOrContentClick(sender, e);
        }
        private void LoadStudentResults(int studentId)
        {
            // Connection string to your database
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            // SQL query to fetch required columns for the selected student
            string query = @"
        SELECT 
            Subject, 
            ClassScore, 
            ExamScore, 
            TotalScore, 
            Position, 
            Grades, 
            Remarks 
        FROM StudentScores
        WHERE StudentID = @StudentID";

            // Use a DataTable to store and bind the data
            DataTable resultsTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StudentID", studentId);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(resultsTable);
            }

            // Bind the DataTable to the DataGridView
            dataGridView1.DataSource = resultsTable;

            // Configure column headers
            ConfigureDataGridViewColumns();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            //Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True
            // DEPLOYMENT CONNECTION STRING - @"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security = True

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void btnDeleteExams_Click(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {

        }

        private void btnViewExams_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Check if the search box is not empty
            string searchValue = txtSearch.Text.Trim();

            // Define the connection string
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

            // Define the search query (example: searches by FirstName, LastName, or StudentID)
            string searchQuery = "SELECT StudentID, StudentName,Class,Subject, ClassScore, ExamScore, TotalScore, Position,Grades,Remarks  " +
                                 "FROM StudentScores " +
                                 "WHERE StudentName LIKE @SearchValue OR Class LIKE @SearchValue OR Subject LIKE @SearchValue OR ClassScore LIKE @SearchValue OR ExamScore LIKE @SearchValue OR TotalScore LIKE @SearchValue OR Position LIKE @SearchValue OR Grades LIKE @SearchValue OR Remarks LIKE @SearchValue OR StudentID LIKE @SearchValue";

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

                        // Configure column headers
                        ConfigureDataGridViewColumns();
                    }
                }
                catch (Exception ex)
                {
                    // Handle any errors that occur
                    MessageBox.Show($"An error occurred while searching: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtClassScore_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalAndGrade();
        }

        private void txtExam_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalAndGrade();
        }
        private void CalculateTotalAndGrade()
        {
            // Check if ClassScore and ExamScore are valid numbers
            if (double.TryParse(txtClassScore.Text, out double classScore) &&
                double.TryParse(txtExam.Text, out double examScore))
            {
                // Calculate TotalScore
                double totalScore = classScore + examScore;
                txtTotal.Text = totalScore.ToString();

                // Determine Grade
                string grade = CalculateGrade(totalScore);
                Grade.SelectedItem = grade; // Set ComboBox value

                // Determine Remarks based on Grade
                string remarks = GetRemarks(grade);
                Remarks.SelectedItem = remarks; // Set ComboBox value
            }
            else
            {
                txtTotal.Text = "";
                Grade.SelectedItem = null;
                Remarks.SelectedItem = null;
            }
        }
        private string CalculateGrade(double totalScore)
        {
            if (totalScore >= 80) return "A";
            else if (totalScore >= 70) return "B+";
            else if (totalScore >= 65) return "B";
            else if (totalScore >= 60) return "C+";
            else if (totalScore >= 50) return "C";
            else if (totalScore >= 45) return "D";
            else if (totalScore >= 40) return "E";
            else return "F";
        }
        private string GetRemarks(string grade)
        {
            switch (grade)
            {
                case "A": return "Excellent";
                case "B+": return "Very Good";
                case "B": return "Good";
                case "C+": return "Satisfactory";
                case "C": return "Average";
                case "D": return "Needs Improvement";
                case "E": return "Poor";
                default: return "Fail";
            }
        }
        public class Student
        {
            public int StudentID { get; set; }
            public string StudentName { get; set; }
            public string Class { get; set; }
            public string Subject { get; set; }
            public int ClassScore { get; set; }
            public int ExamScore { get; set; }
            public double TotalScore { get; set; }
            public int Position { get; set; } // Ensure this property exists
        }

       
        
        private void PrintStudentReport(string studentName, string className)
        {
            Bitmap bitmap = new Bitmap(dataGridView1.Width, dataGridView1.Height);
            dataGridView1.DrawToBitmap(bitmap, new Rectangle(0, 0, dataGridView1.Width, dataGridView1.Height));

            string Class = className; // Use the passed className parameter
            string Position = string.Empty;

            // First try to get position from StudentSummary table (updated positions)
            using (SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
            {
                string positionQuery = "SELECT Position FROM StudentSummary WHERE StudentName = @StudentName AND Class = @Class";
                SqlCommand positionCommand = new SqlCommand(positionQuery, connection);
                positionCommand.Parameters.AddWithValue("@StudentName", studentName);
                positionCommand.Parameters.AddWithValue("@Class", className ?? "");
                connection.Open();

                object positionResult = positionCommand.ExecuteScalar();
                if (positionResult != null)
                {
                    Position = positionResult.ToString();
                }
                else
                {
                    // Fallback to StudentScores table if not found in StudentSummary (filter by current term/year)
                    string fallbackQuery = "SELECT TOP 1 Class, Position FROM StudentScores WHERE StudentName = @StudentName AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), '')) AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), '')) ORDER BY StudentID DESC";
                    SqlCommand fallbackCommand = new SqlCommand(fallbackQuery, connection);
                    fallbackCommand.Parameters.AddWithValue("@StudentName", studentName);
                    fallbackCommand.Parameters.AddWithValue("@Term", (GetCurrentTerm() ?? string.Empty).Trim());
                    fallbackCommand.Parameters.AddWithValue("@Year", (GetCurrentYear() ?? string.Empty).Trim());
                    SqlDataReader reader = fallbackCommand.ExecuteReader();
                    if (reader.Read())
                    {
                        Class = reader["Class"].ToString();
                        Position = reader["Position"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Student name not found.");
                        return;
                    }
                }
            }

            // Fetch updated student scores
            DataTable studentScores = new DataTable();
            using (SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
            {
                string query =
                    "WITH Ranked AS ( " +
                    "  SELECT *, ROW_NUMBER() OVER (PARTITION BY Subject ORDER BY StudentID DESC) AS rn " +
                    "  FROM StudentScores " +
                    "  WHERE StudentName = @StudentName AND Class = @Class " +
                    "    AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), '')) " +
                    "    AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), '')) " +
                    ") " +
                    "SELECT Subject, ClassScore, ExamScore, TotalScore, Position, Grades, Remarks, Class FROM Ranked WHERE rn = 1 " +
                    "ORDER BY CASE LTRIM(RTRIM(Subject)) " +
                    "WHEN 'English' THEN 1 " +
                    "WHEN 'Mathematics' THEN 2 " +
                    "WHEN 'Integrated Science' THEN 3 " +
                    "WHEN 'R.M.E' THEN 4 " +
                    "WHEN 'Computing' THEN 5 " +
                    "WHEN 'OWOP' THEN 6 " +
                    "WHEN 'History' THEN 7 " +
                    "WHEN 'Creative Arts' THEN 8 " +
                    "WHEN 'Asante Twi' THEN 9 " +
                    "WHEN 'Numeracy' THEN 10 " +
                    "WHEN 'Literacy' THEN 11 " +
                    "WHEN 'Writing' THEN 12 " +
                    "WHEN 'Language Literacy' THEN 13 " +
                    "ELSE 999 END, LTRIM(RTRIM(Subject))";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StudentName", studentName);
                command.Parameters.AddWithValue("@Class", Class);
                string selectedTermPrint = GetCurrentTerm()?.Trim() ?? string.Empty;
                string selectedYearPrint = GetCurrentYear()?.Trim() ?? string.Empty;
                command.Parameters.AddWithValue("@Term", selectedTermPrint);
                command.Parameters.AddWithValue("@Year", selectedYearPrint);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(studentScores);
            }

            // Print document
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += (sender, e) =>
            {
                Graphics graphics = e.Graphics;

                string imagePath = Path.Combine(Application.StartupPath, "crest-lib.png");

                try
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    Image logo = Image.FromFile(imagePath);
                    int logoWidth = 100, logoHeight = 100;
                    int logoX = (e.PageBounds.Width - logoWidth) / 2;
                    int logoY = 50;
                    graphics.DrawImage(logo, new Rectangle(logoX, logoY, logoWidth, logoHeight));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading logo: " + ex.Message);
                }

                //font for the title header (LIBERTY........)
                Font titleFont = new Font("Times New Roman", 17, FontStyle.Bold);
                //font for the labels after the title, Address, location, telephone, email, and the table header texts.
                Font headerFont = new Font("Times New Roman", 11, FontStyle.Regular);
                //font for subheader Student's report........
                Font subHeaderFont = new Font("Times New Roman", 11, FontStyle.Bold);
                //font for the text below the table Attendance....................
                Font contentFont = new Font("Times New Roman", 11, FontStyle.Regular);
                Brush blackBrush = Brushes.Black;
                Brush greenBrush = new SolidBrush(Color.Black);

                // Title Header
                string title = "LIBERTY EDUCATIONAL COMPLEX ";

                SizeF titleSize = graphics.MeasureString(title, titleFont);
                graphics.DrawString(title, titleFont, blackBrush, (e.PageBounds.Width - titleSize.Width) / 2, 20);
                try
                {
                    float lineHeight = titleFont.GetHeight(graphics); // Get the height of one line
                    float zPos = 20 + titleSize.Height + (2 * lineHeight); // Adjust yPos for two lines
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
                // Address and Contact Information
                string address = "\n" +
                 "Address: BOX 397 TECHIMAN \n" +
                 "\n";
                string location = "          \n " +
                "                             \n" +
                "Location: NEW OYINASE";

                string telephone = "\n" +
                "Telephone: 0247652796,\n " +
                " 0546552529";
                string email = " \n " +
                "\n " +
                "\n " +
                "Email: Liberty24@gmail.com";
                string noonroll = " \n " +
                "No. On Roll:";
                string term = "\n " +
                "Term;";
                string nextterm = "\n " +
                "Next Term Begins; ";
                string promoted = "\n " +
                "Promoted to;";
                graphics.DrawString(address, headerFont, blackBrush, 20, 60);
                graphics.DrawString(location, headerFont, blackBrush, 20, 80);
                graphics.DrawString(telephone, headerFont, blackBrush, e.PageBounds.Width - 260, 60);
                graphics.DrawString(email, headerFont, blackBrush, e.PageBounds.Width - 280, 69);
                graphics.DrawString(term, headerFont, blackBrush, e.PageBounds.Width - 252, 260);
                graphics.DrawString(nextterm, headerFont, blackBrush, e.PageBounds.Width - 252, 300);
                graphics.DrawString(promoted, headerFont, blackBrush, e.PageBounds.Width - 252, 340);
                graphics.DrawString(noonroll, headerFont, blackBrush, 20, 340);

                string reportHeader = "\n\nStudent's Terminal Report";
                SizeF reportHeaderSize = graphics.MeasureString(reportHeader, subHeaderFont);
                graphics.DrawString(reportHeader, subHeaderFont, greenBrush, (e.PageBounds.Width - reportHeaderSize.Width) / 2, 165);

                graphics.DrawString($"\nName: {studentName}", headerFont, blackBrush, 20, 220);
                graphics.DrawString($"\nClass: {Class}", headerFont, blackBrush, 20, 260);
                graphics.DrawString($"Position In Class: {Position}", headerFont, blackBrush, e.PageBounds.Width - 252, 220);

                string[] displayHeaders = { "Subject", "ClassScore(50%)", "ExamScore(50%)", "TotalScore(100%)", "Position", "Grades", "Remarks" };
                string[] dataKeys = { "Subject", "ClassScore", "ExamScore", "TotalScore", "Position", "Grades", "Remarks" };
                float yPos = 400;
                float xPos = 40;
                float[] columnWidths = { 129, 118, 118, 120, 80, 70, 100 };

                for (int i = 0; i < displayHeaders.Length; i++)
                {
                    graphics.FillRectangle(Brushes.LightGray, xPos, yPos, columnWidths[i], 30);
                    graphics.DrawRectangle(Pens.Black, xPos, yPos, columnWidths[i], 30);
                    graphics.DrawString(displayHeaders[i], headerFont, blackBrush, xPos + 5, yPos + 5);
                    xPos += columnWidths[i];
                }

                yPos += 30;
                int totalScoreSum = 0;

                foreach (DataRow row in studentScores.Rows)
                {
                    if (row[0].ToString().Trim().ToUpper() == "TOTAL")
                        continue;

                    xPos = 40;
                    for (int i = 0; i < displayHeaders.Length; i++)
                    {
                        string cellValue = row[i].ToString();
                        if (i == 3 && int.TryParse(cellValue, out int score))
                        {
                            totalScoreSum += score;
                        }

                        graphics.DrawRectangle(Pens.Black, xPos, yPos, columnWidths[i], 30);
                        graphics.DrawString(cellValue, contentFont, blackBrush, xPos + 5, yPos + 5);
                        xPos += columnWidths[i];
                    }
                    yPos += 30;
                }

                // Draw TOTAL row
                xPos = 40;
                for (int i = 0; i < dataKeys.Length; i++)
                {
                    string cellValue = "";

                    if (dataKeys[i] == "Subject")
                        cellValue = "TOTAL";
                    else if (dataKeys[i] == "TotalScore")
                        cellValue = totalScoreSum.ToString();

                    graphics.DrawRectangle(Pens.Black, xPos, yPos, columnWidths[i], 30);
                    graphics.DrawString(cellValue, contentFont, blackBrush, xPos + 5, yPos + 5);
                    xPos += columnWidths[i];
                }

                yPos += 30;

                // Additional Information
                string additionalInfo = "                                                                  \n" +
                                         "                                                                  \n" +
                                         "                                                                  \n" +
                                        "Attendance: __________________________ Out of___________________________82_______________________________  \n" +

                                        "                                                                  \n" +
                                        "Conduct: _______________________________________                Attitude: _______________________________________\n" +
                                        "\n" +
                                        "Headmaster's Remarks: _______________________________________________                                                                  \n" +
                                        "\n" +

                                        "                                                                  \n" +
                                        "                                                  " + "                                                                                          Signature: ________________________";


                graphics.DrawString(additionalInfo, contentFont, blackBrush, 20, yPos + 50);
            };

            PrintPreviewDialog previewDialog = new PrintPreviewDialog { Document = printDocument };
            previewDialog.ShowDialog();
        }


        private void printDocument1_PrintPage_1()
        {
            /*ORIGINAL CODE FOR THE PRINT PREVIEW
             
             * Bitmap bitmap = new Bitmap(dataGridView1.Width, dataGridView1.Height);
            dataGridView1.DrawToBitmap(bitmap, new Rectangle(0, 0, dataGridView1.Width, dataGridView1.Height));
            e.Graphics.DrawImage(bitmap, 50, 50);

            string Class = string.Empty;
            string Position = string.Empty;
            int studentId = 0;

            // Step 1: Get the student ID and class
            using (SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
            {
                //Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True
                string query = "SELECT TOP 1 StudentID, Class, Position FROM StudentScores WHERE StudentName = @StudentName ORDER BY StudentID DESC";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StudentName", studentName);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    studentId = Convert.ToInt32(reader["StudentID"]);
                    Class = reader["Class"].ToString();
                    Position = reader["Position"].ToString();
                }
                else
                {
                    MessageBox.Show("Student name not found.");
                    return;
                }
            }

            // Fetch updated student scores
            DataTable studentScores = new DataTable();
            using (SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
            {
                string query = "SELECT Subject, ClassScore, ExamScore, TotalScore, Position, Grades, Remarks, Class FROM StudentScores WHERE StudentName = @StudentName AND Term = @Term AND Year = @Year ORDER BY Subject";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StudentName", studentName);
                string selectedTermPrint = GetCurrentTerm();
                string selectedYearPrint = GetCurrentYear();
                command.Parameters.AddWithValue("@Term", selectedTermPrint);
                command.Parameters.AddWithValue("@Year", selectedYearPrint);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(studentScores);
            }

            // Print document
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += (sender, e) =>
            {
                

                Graphics graphics = e.Graphics;
                
                string imagePath = Path.Combine(Application.StartupPath, "crest-lib.png");

                try
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    
                    Image logo = Image.FromFile(imagePath);
                    int logoWidth = 100, logoHeight = 100;
                    int logoX = (e.PageBounds.Width - logoWidth) / 2;
                    int logoY = 50;
                    graphics.DrawImage(logo, new Rectangle(logoX, logoY, logoWidth, logoHeight));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading logo: " + ex.Message);
                }

                //font for the title header (LIBERTY........)
                Font titleFont = new Font("Times New Roman", 17, FontStyle.Bold);
                //font for the labels after the title, Address, location, telephone, email, and the table header texts.
                Font headerFont = new Font("Times New Roman", 11, FontStyle.Regular);
                //font for subheader Student's report........
                Font subHeaderFont = new Font("Times New Roman", 11, FontStyle.Bold);
                //font for the text below the table Attendance....................
                Font contentFont = new Font("Times New Roman", 11, FontStyle.Regular);
                Brush blackBrush = Brushes.Black;
                Brush greenBrush = new SolidBrush(Color.Black);

                // Title Header
                string title = "LIBERTY EDUCATIONAL COMPLEX ";

                SizeF titleSize = graphics.MeasureString(title, titleFont);
                graphics.DrawString(title, titleFont, blackBrush, (e.PageBounds.Width - titleSize.Width) / 2, 20);
                try
                {
                    float lineHeight = titleFont.GetHeight(graphics); // Get the height of one line
                    float zPos = 20 + titleSize.Height + (2 * lineHeight); // Adjust yPos for two lines
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
                // Address and Contact Information
                string address = "\n" +
                 "Address: BOX 397 TECHIMAN \n" +
                 "\n";
                string location = "          \n " +
                "                             \n" +
                "Location: NEW OYINASE";

                string telephone = "\n" +
                "Telephone: 0247652796,\n " +
                " 0546552529";
                string email = " \n " +
                "\n " +
                "\n " +
                "Email: Liberty24@gmail.com";
                string noonroll = " \n " +
                "No. On Roll:";
                string term = "\n " +
                "Term;";
                string nextterm = "\n " +
                "Next Term Begins; ";
                string promoted = "\n " +
                "Promoted to;";
                graphics.DrawString(address, headerFont, blackBrush, 20, 60);
                graphics.DrawString(location, headerFont, blackBrush, 20, 80);
                graphics.DrawString(telephone, headerFont, blackBrush, e.PageBounds.Width - 260, 60);
                graphics.DrawString(email, headerFont, blackBrush, e.PageBounds.Width - 280, 69);
                graphics.DrawString(term, headerFont, blackBrush, e.PageBounds.Width - 252, 260);
                graphics.DrawString(nextterm, headerFont, blackBrush, e.PageBounds.Width - 252, 300);
                graphics.DrawString(promoted, headerFont, blackBrush, e.PageBounds.Width - 252, 340);
                graphics.DrawString(noonroll, headerFont, blackBrush, 20, 340);

                string reportHeader = "\n\nStudent's Terminal Report";
                SizeF reportHeaderSize = graphics.MeasureString(reportHeader, subHeaderFont);
                graphics.DrawString(reportHeader, subHeaderFont, greenBrush, (e.PageBounds.Width - reportHeaderSize.Width) / 2, 165);

                graphics.DrawString($"\nStudent ID: {studentId}", headerFont, blackBrush, 20, 220);
                graphics.DrawString($"\nName: {studentName}", headerFont, blackBrush, 20, 260);
                graphics.DrawString($"\nClass: {Class}", headerFont, blackBrush, 20, 300);
                graphics.DrawString($"Position In Class: {Position}", headerFont, blackBrush, e.PageBounds.Width - 252, 220);
                // graphics.DrawString($"\nPosition In Class: {Position}", headerFont, blackBrush, e.PageBounds.Width - 252, 220);

                string[] displayHeaders = { "Subject", "ClassScore(50%)", "ExamScore(50%)", "TotalScore(100%)", "Position", "Grades", "Remarks" };
                string[] dataKeys = { "Subject", "ClassScore", "ExamScore", "TotalScore", "Position", "Grades", "Remarks" };
                float yPos = 400;
                float xPos = 40;
                float[] columnWidths = { 129, 118, 118, 120, 80, 70, 100 };

                for (int i = 0; i < displayHeaders.Length; i++)
                {
                    graphics.FillRectangle(Brushes.LightGray, xPos, yPos, columnWidths[i], 30);
                    graphics.DrawRectangle(Pens.Black, xPos, yPos, columnWidths[i], 30);
                    graphics.DrawString(displayHeaders[i], headerFont, blackBrush, xPos + 5, yPos + 5);
                    xPos += columnWidths[i];
                }

                yPos += 30;
                int totalScoreSum = 0;

                foreach (DataRow row in studentScores.Rows)
                {
                    if (row[0].ToString().Trim().ToUpper() == "TOTAL")
                        continue;

                    xPos = 40;
                    for (int i = 0; i < displayHeaders.Length; i++)
                    {
                        string cellValue = row[i].ToString();
                        if (i == 3 && int.TryParse(cellValue, out int score))
                        {
                            totalScoreSum += score;
                        }

                        graphics.DrawRectangle(Pens.Black, xPos, yPos, columnWidths[i], 30);
                        graphics.DrawString(cellValue, contentFont, blackBrush, xPos + 5, yPos + 5);
                        xPos += columnWidths[i];
                    }
                    yPos += 30;
                }

                // Draw TOTAL row
                xPos = 40;
                for (int i = 0; i < dataKeys.Length; i++)
                {
                    string cellValue = "";

                    if (dataKeys[i] == "Subject")
                        cellValue = "TOTAL";
                    else if (dataKeys[i] == "TotalScore")
                        cellValue = totalScoreSum.ToString();

                    graphics.DrawRectangle(Pens.Black, xPos, yPos, columnWidths[i], 30);
                    graphics.DrawString(cellValue, contentFont, blackBrush, xPos + 5, yPos + 5);
                    xPos += columnWidths[i];
                }

                yPos += 30;

                // Additional Information
                string additionalInfo = "                                                                  \n" +
                                         "                                                                  \n" +
                                         "                                                                  \n" +
                                        "Attendance: __________________________ Out of___________________________82_______________________________  \n" +

                                        "                                                                  \n" +
                                        "Conduct: _______________________________________                Attitude: _______________________________________\n" +
                                        "\n" +
                                        "Headmaster's Remarks: _______________________________________________                                                                  \n" +
                                        "\n" +

                                        "                                                                  \n" +
                                        "                                                  " + "                                                                                          Signature: ________________________";


                graphics.DrawString(additionalInfo, contentFont, blackBrush, 20, yPos + 50);
            };

            PrintPreviewDialog previewDialog = new PrintPreviewDialog { Document = printDocument };
            previewDialog.ShowDialog();  */

        }

        private void printDocument1_PrintPage_1(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Bitmap bitmap = new Bitmap(this.dataGridView1.Width, this.dataGridView1.Height);
            dataGridView1.DrawToBitmap(bitmap, new Rectangle(0, 0, this.dataGridView1.Width, this.dataGridView1.Height));
            e.Graphics.DrawImage(bitmap, 50, 50); // Adjust margins as needed

        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void btnRankSelection_Click(object sender, EventArgs e)
        {
            var selectedRows = dataGridView1.SelectedRows
                                .Cast<DataGridViewRow>()
                                .Where(r => r.Cells["TotalScore"].Value != null)
                                .ToList();

            if (selectedRows.Count == 0)
            {
                MessageBox.Show("Please select one or more rows to rank.");
                return;
            }

            var sorted = selectedRows
                            .OrderByDescending(r => Convert.ToInt32(r.Cells["TotalScore"].Value))
                            .ToList();

            int position = 1;
            int rank = 1;
            int prevScore = -1;

            foreach (var row in sorted)
            {
                int score = Convert.ToInt32(row.Cells["TotalScore"].Value);

                if (score != prevScore)
                    rank = position;

                row.Cells["Position"].Value = GetOrdinal(rank);

                prevScore = score;
                position++;
            }

            MessageBox.Show("Ranking complete.");

        }

        /*private void Remarks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }*/

        /* private void label19_Click(object sender, EventArgs e)
         {

         }*/

        private void Main_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnUpdate.PerformClick(); // triggers the Update button
            }
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validate input fields first
                if (string.IsNullOrWhiteSpace(txtName.Text.Trim()))
                {
                    MessageBox.Show("Please enter a student name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(ClassCombo.Text.Trim()))
                {
                    MessageBox.Show("Please select a class.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ClassCombo.Focus();
                    return;
                }

                // Check if student exists in the Student table before allowing save to StudentScores
                using (SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    conn.Open();

                    // First, check if the student exists in the Student table
                    string checkQuery = "SELECT COUNT(*) FROM Student WHERE StudentName = @StudentName AND Class = @Class";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@StudentName", txtName.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@Class", ClassCombo.Text.Trim());

                        int studentExists = (int)checkCmd.ExecuteScalar();
                        if (studentExists == 0)
                        {
                            MessageBox.Show("This student is not found in the database. Consult your Administrator.", "Student Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtName.Focus();
                            return;
                        }
                    }

                    // If student exists, proceed with saving to StudentScores
                    string insertQuery = @"INSERT INTO StudentScores 
                                (StudentName, Class, Subject, ClassScore, ExamScore, TotalScore, Position, Grades, Remarks, Term, Year)
                               VALUES 
                                (@StudentName, @Class, @Subject, @ClassScore, @ExamScore, @TotalScore, @Position, @Grades, @Remarks, @Term, @Year);
                               SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentName", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Class", ClassCombo.Text.Trim());
                        cmd.Parameters.AddWithValue("@Subject", Subject.Text);
                        cmd.Parameters.AddWithValue("@ClassScore", float.Parse(txtClassScore.Text));
                        cmd.Parameters.AddWithValue("@ExamScore", float.Parse(txtExam.Text));
                        cmd.Parameters.AddWithValue("@TotalScore", float.Parse(txtTotal.Text));
                        cmd.Parameters.AddWithValue("@Position", txtPosition.Text);
                        cmd.Parameters.AddWithValue("@Grades", Grade.Text);
                        cmd.Parameters.AddWithValue("@Remarks", Remarks.Text);
                        cmd.Parameters.AddWithValue("@Term", Termcombo.Text);
                        cmd.Parameters.AddWithValue("@Year", YearCombo.Text);

                        object newId = cmd.ExecuteScalar();
                        txtStudentID.Text = newId.ToString(); // Automatically show the generated ID
                        MessageBox.Show("Student data saved successfully!");
                    }
                }

                // Save Duration data
                SaveDurationData();

                // Refresh the DataGridView
                btnViewExams_Click_1(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStudentID.Text))
                {
                    MessageBox.Show("Please select a record to update.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int studentId;
                if (!int.TryParse(txtStudentID.Text, out studentId))
                {
                    MessageBox.Show("Invalid Student ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();

                    string updateQuery = @"UPDATE StudentScores 
                                   SET StudentName = @StudentName, 
                                       Class = @Class, 
                                       Subject = @Subject, 
                                       ClassScore = @ClassScore, 
                                       ExamScore = @ExamScore, 
                                       TotalScore = @TotalScore, 
                                       Position = @Position, 
                                       Grades = @Grades, 
                                       Remarks = @Remarks,
                                       Term = @Term,
                                       Year = @Year
                                   WHERE StudentID = @StudentID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", studentId);
                        cmd.Parameters.AddWithValue("@StudentName", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Class", ClassCombo.Text.Trim());
                        cmd.Parameters.AddWithValue("@Subject", Subject.Text.Trim());
                        cmd.Parameters.AddWithValue("@ClassScore", float.Parse(txtClassScore.Text));
                        cmd.Parameters.AddWithValue("@ExamScore", float.Parse(txtExam.Text));
                        cmd.Parameters.AddWithValue("@TotalScore", float.Parse(txtTotal.Text));
                        cmd.Parameters.AddWithValue("@Position", txtPosition.Text.Trim());
                        cmd.Parameters.AddWithValue("@Grades", Grade.Text.Trim());
                        cmd.Parameters.AddWithValue("@Remarks", Remarks.Text.Trim());
                        cmd.Parameters.AddWithValue("@Term", Termcombo.Text);
                        cmd.Parameters.AddWithValue("@Year", YearCombo.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Updated Successfully.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No record was updated. Make sure the Student ID exists.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }

                // Update Duration data
                SaveDurationData();

                // Refresh the DataGridView
                btnViewExams_Click_1(sender, e);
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

        private void btnViewExams_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Establish the database connection
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open(); // Open the connection

                    // Create the SQL command
                    using (SqlCommand cnn = new SqlCommand("SELECT StudentID, StudentName, Class, Subject, ClassScore, ExamScore, TotalScore, Position, Grades, Remarks FROM StudentScores", con))
                    {
                        // Use SqlDataAdapter to fetch data
                        SqlDataAdapter da = new SqlDataAdapter(cnn);
                        DataTable table = new DataTable();
                        da.Fill(table);

                        // Bind data to the DataGridView
                        dataGridView1.DataSource = table;

                        // Configure column headers
                        ConfigureDataGridViewColumns();
                    }
                }
            }
            catch (SqlException ex)
            {
                // Handle SQL-related exceptions
                MessageBox.Show($"A database error occurred: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Handle other general exceptions
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Clear all textboxes except Termcombo, YearCombo, DateTimePicker1, and Promotecombo
                txtStudentID.Clear();
                txtName.Clear();
                ClassCombo.SelectedIndex = -1; // Resets to no selection
                Subject.SelectedIndex = -1; // Resets to no selection
                txtClassScore.Clear();
                txtExam.Clear();
                txtTotal.Clear();
                txtPosition.Clear();
                Grade.SelectedIndex = -1; // Resets to no selection
                Remarks.SelectedIndex = -1;

                // Note: Termcombo, YearCombo, DateTimePicker1, and Promotecombo are NOT cleared
                // as per requirements - they should only be changed when user manually makes changes

                // Optionally, reset focus to the first field
                txtStudentID.Focus();

                // Notify user (optional)
                MessageBox.Show("Form has been reset.", "Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Handle any unexpected errors
                MessageBox.Show($"An error occurred while resetting: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteExams_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Establish the connection to the database
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();

                    // Create and configure the SQL command
                    using (SqlCommand cnn = new SqlCommand("DELETE FROM StudentScores WHERE StudentID = @StudentID", con))
                    {
                        // Add parameter to prevent SQL injection
                        cnn.Parameters.AddWithValue("@StudentID", txtStudentID.Text);

                        // Execute the command
                        int rowsAffected = cnn.ExecuteNonQuery();

                        // Notify the user of the result
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Deleted Successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No record found with the specified Student Name.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                // Handle database-specific errors
                MessageBox.Show($"A database error occurred: {sqlEx.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Handle general errors
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtName.Text))
            {
                // Get the student's class and refresh positions before printing
                string className = GetStudentClass(txtName.Text);
                if (!string.IsNullOrWhiteSpace(className))
                {
                    RefreshPositionsForClass(className);

                    // Increment report counter by 1 for single student print
                    IncrementReportsPrinted(1);
                    UpdateAdminCountersUI();

                    PrintStudentReport1(txtName.Text, className);
                }
                else
                {
                    MessageBox.Show("Student not found or no class assigned.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter a student name to print their report card.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRankSelection_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Define valid classes and subjects
                var validClasses = new List<string> { "Creche", "K.G 1", "K.G 2", "Basic 1", "Basic 2", "Basic 3", "Basic 4", "Basic 5", "Basic 6" };
                var validSubjects = new List<string> { "English", "Mathematics", "Integrated Science", "R.M.E", "Computing",
            "OWOP", "History", "Creative Arts", "Asante Twi", "Numeracy", "Literacy", "Writing", "Language Literacy" };

                // Get selected rows
                var selectedRows = dataGridView1.SelectedRows
                    .Cast<DataGridViewRow>()
                    .Where(r => r.Cells["TotalScore"].Value != null)
                    .ToList();

                if (selectedRows.Count == 0)
                {
                    MessageBox.Show("Please select one or more rows to rank.");
                    return;
                }

                // Check for single class and subject
                var distinctClasses = selectedRows.Select(r => r.Cells["Class"].Value?.ToString()).Distinct().ToList();
                var distinctSubjects = selectedRows.Select(r => r.Cells["Subject"].Value?.ToString()).Distinct().ToList();

                if (distinctClasses.Count > 1)
                {
                    MessageBox.Show("Please select rows from only one class for ranking.");
                    return;
                }

                if (distinctSubjects.Count > 1)
                {
                    MessageBox.Show("Please select rows from only one subject for ranking.");
                    return;
                }

                // Validate class and subject
                if (!validClasses.Contains(distinctClasses.FirstOrDefault()))
                {
                    MessageBox.Show("Invalid or missing class selected.");
                    return;
                }

                if (!validSubjects.Contains(distinctSubjects.FirstOrDefault()))
                {
                    MessageBox.Show("Invalid or missing subject selected.");
                    return;
                }

                // Rank the selected rows
                var sorted = selectedRows
                    .OrderByDescending(r => Convert.ToDouble(r.Cells["TotalScore"].Value)) // Changed to double to match schema
                    .ToList();

                int position = 1;
                int rank = 1;
                double prevScore = -1;

                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();

                    foreach (var row in sorted)
                    {
                        double score = Convert.ToDouble(row.Cells["TotalScore"].Value);

                        if (score != prevScore)
                            rank = position;

                        // Update DataGridView
                        row.Cells["Position"].Value = GetOrdinal(rank);

                        // Update database
                        int studentId = Convert.ToInt32(row.Cells["StudentID"].Value);
                        string updateQuery = @"UPDATE StudentScores 
                                      SET Position = @Position 
                                      WHERE StudentID = @StudentID 
                                      AND Class = @Class 
                                      AND Subject = @Subject";

                        using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                        {
                            cmd.Parameters.AddWithValue("@Position", GetOrdinal(rank));
                            cmd.Parameters.AddWithValue("@StudentID", studentId);
                            cmd.Parameters.AddWithValue("@Class", distinctClasses.First());
                            cmd.Parameters.AddWithValue("@Subject", distinctSubjects.First());
                            cmd.ExecuteNonQuery();
                        }

                        prevScore = score;
                        position++;
                    }
                }

                // Refresh DataGridView to reflect changes
                btnViewExams_Click_1(sender, e);

                MessageBox.Show("Ranking complete and saved to database.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            /*var selectedRows = dataGridView1.SelectedRows
                                            .Cast<DataGridViewRow>()
                                            .Where(r => r.Cells["TotalScore"].Value != null)
                                            .ToList();

            if (selectedRows.Count == 0)
            {
                MessageBox.Show("Please select one or more rows to rank.");
                return;
            }

            var sorted = selectedRows
                            .OrderByDescending(r => Convert.ToInt32(r.Cells["TotalScore"].Value))
                            .ToList();

            int position = 1;
            int rank = 1;
            int prevScore = -1;

            foreach (var row in sorted)
            {
                int score = Convert.ToInt32(row.Cells["TotalScore"].Value);

                if (score != prevScore)
                    rank = position;

                row.Cells["Position"].Value = GetOrdinal(rank);

                prevScore = score;
                position++;
            }

            MessageBox.Show("Ranking complete.");*/

        }

        private void txtClassScore_TextChanged_1(object sender, EventArgs e)
        {
            CalculateTotalAndGrade();
        }

        private void txtExam_TextChanged_1(object sender, EventArgs e)
        {
            CalculateTotalAndGrade();
        }

        private void btnRankClass_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ClassCombo.Text))
                {
                    MessageBox.Show("Please select a class to rank.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string selectedClass = ClassCombo.Text.Trim();
                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True";

                string query = "SELECT StudentID, StudentName, SUM(TotalScore) as TotalClassScore " +
                               "FROM StudentScores WHERE Class = @Class GROUP BY StudentID, StudentName ORDER BY TotalClassScore DESC";
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Class", selectedClass);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        int position = 1;
                        int rank = 1;
                        double prevScore = -1;

                        foreach (DataRow row in dt.Rows)
                        {
                            double score = Convert.ToDouble(row["TotalClassScore"]);
                            if (Math.Abs(score - prevScore) > 0.001)
                                rank = position;

                            string ordinal = GetOrdinal(rank);
                            string updateQuery = "UPDATE StudentScores SET PositionInClass = @Position WHERE StudentID = @StudentID AND Class = @Class";
                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                            {
                                updateCmd.Parameters.AddWithValue("@Position", ordinal);
                                updateCmd.Parameters.AddWithValue("@StudentID", row["StudentID"]);
                                updateCmd.Parameters.AddWithValue("@Class", selectedClass);
                                updateCmd.ExecuteNonQuery();
                            }

                            prevScore = score;
                            position++;
                        }
                    }
                }

                btnViewExams_Click(sender, e);
                MessageBox.Show("Class ranking completed and saved to database.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error ranking class: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportAll_Click(object sender, EventArgs e)
        {

        }

        private void btnTestPdf_Click(object sender, EventArgs e)
        {

        }

        private void Grade_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnPosition_Click(object sender, EventArgs e)
        {
            Position po = new Position();
            po.Show();
        }

        private void RefreshPositionsForClass(string className)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();

                    // Clear existing positions for this class in StudentSummary
                    string clearQuery = "DELETE FROM StudentSummary WHERE Class = @Class";
                    using (SqlCommand clearCmd = new SqlCommand(clearQuery, con))
                    {
                        clearCmd.Parameters.AddWithValue("@Class", className);
                        clearCmd.ExecuteNonQuery();
                    }

                    // Insert new summary data for the class filtered by selected term and year
                    string insertQuery = @"
                        INSERT INTO StudentSummary (StudentName, Class, Total)
                        SELECT StudentName, Class, SUM(TotalScore) as Total
                        FROM StudentScores 
                        WHERE Class = @Class AND Term = @Term AND Year = @Year
                        GROUP BY StudentName, Class";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                    {
                        string selectedTerm = GetCurrentTerm();
                        string selectedYear = GetCurrentYear();
                        insertCmd.Parameters.AddWithValue("@Class", className);
                        insertCmd.Parameters.AddWithValue("@Term", selectedTerm);
                        insertCmd.Parameters.AddWithValue("@Year", selectedYear);
                        insertCmd.ExecuteNonQuery();
                    }

                    // Calculate positions for the class
                    string selectQuery = "SELECT SummaryID, Total FROM StudentSummary WHERE Class = @Class ORDER BY Total DESC";
                    DataTable summaryTable = new DataTable();
                    using (SqlCommand selectCmd = new SqlCommand(selectQuery, con))
                    {
                        selectCmd.Parameters.AddWithValue("@Class", className);
                        SqlDataAdapter da = new SqlDataAdapter(selectCmd);
                        da.Fill(summaryTable);
                    }

                    int position = 1;
                    int rank = 1;
                    double prevScore = -1;

                    foreach (DataRow row in summaryTable.Rows)
                    {
                        double score = Convert.ToDouble(row["Total"]);
                        int summaryId = Convert.ToInt32(row["SummaryID"]);

                        if (Math.Abs(score - prevScore) > 0.001)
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
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing positions: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetStudentClass(string studentName)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();
                    // Prefer class for the currently selected term/year
                    string termSpecificQuery = "SELECT TOP 1 Class FROM StudentScores WHERE StudentName = @StudentName AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), '')) AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), '')) ORDER BY StudentID DESC";
                    using (SqlCommand cmd = new SqlCommand(termSpecificQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentName", studentName);
                        cmd.Parameters.AddWithValue("@Term", (GetCurrentTerm() ?? string.Empty).Trim());
                        cmd.Parameters.AddWithValue("@Year", (GetCurrentYear() ?? string.Empty).Trim());
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            return result.ToString();
                        }
                    }

                    // If the user has selected a class in the UI, trust that
                    if (!string.IsNullOrWhiteSpace(ClassCombo.Text))
                    {
                        return ClassCombo.Text.Trim();
                    }

                    // Fallback: any class for the student
                    string anyQuery = "SELECT TOP 1 Class FROM StudentScores WHERE StudentName = @StudentName ORDER BY StudentID DESC";
                    using (SqlCommand cmdAny = new SqlCommand(anyQuery, con))
                    {
                        cmdAny.Parameters.AddWithValue("@StudentName", studentName);
                        object result = cmdAny.ExecuteScalar();
                        return result?.ToString() ?? "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting student class: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return "";
        }

        private void GetStudentIDFromDatabase(string studentName, string className, string subject)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string query = "SELECT TOP 1 StudentID FROM StudentScores WHERE StudentName = @StudentName AND Class = @Class AND Subject = @Subject";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentName", studentName);
                        cmd.Parameters.AddWithValue("@Class", className);
                        cmd.Parameters.AddWithValue("@Subject", subject);
                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            txtStudentID.Text = result.ToString();
                        }
                        else
                        {
                            txtStudentID.Text = "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting student ID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtStudentID.Text = "";
            }
        }

        private void LoadDurationData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();

                    // Load Term data
                    string termQuery = "SELECT DISTINCT Term FROM Duration ORDER BY Term";
                    using (SqlCommand cmd = new SqlCommand(termQuery, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        Termcombo.DataSource = dt;
                        Termcombo.DisplayMember = "Term";
                        Termcombo.ValueMember = "Term";
                    }

                    // Load Year data
                    string yearQuery = "SELECT DISTINCT Year FROM Duration ORDER BY Year";
                    using (SqlCommand cmd = new SqlCommand(yearQuery, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        YearCombo.DataSource = dt;
                        YearCombo.DisplayMember = "Year";
                        YearCombo.ValueMember = "Year";
                    }

                    // Load NextTermBegins data
                    string nextTermQuery = "SELECT TOP 1 NextTermBegins FROM Duration WHERE NextTermBegins IS NOT NULL ORDER BY DurationID DESC";
                    using (SqlCommand cmd = new SqlCommand(nextTermQuery, con))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            DateTimePicker1.Value = Convert.ToDateTime(result);
                        }
                    }

                    // Load Promote data
                    string promoteQuery = "SELECT TOP 1 Promote FROM Duration WHERE Promote IS NOT NULL ORDER BY DurationID DESC";
                    using (SqlCommand cmd = new SqlCommand(promoteQuery, con))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            Promotecombo.Text = result.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading duration data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveDurationData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();

                    // Update or insert Duration data
                    string upsertQuery = @"
                        IF EXISTS (SELECT 1 FROM Duration WHERE Term = @Term AND Year = @Year)
                            UPDATE Duration 
                            SET NextTermBegins = @NextTermBegins, Promote = @Promote 
                            WHERE Term = @Term AND Year = @Year
                        ELSE
                            INSERT INTO Duration (Term, Year, NextTermBegins, Promote) 
                            VALUES (@Term, @Year, @NextTermBegins, @Promote)";

                    using (SqlCommand cmd = new SqlCommand(upsertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@Term", Termcombo.Text);
                        cmd.Parameters.AddWithValue("@Year", YearCombo.Text);
                        cmd.Parameters.AddWithValue("@NextTermBegins", DateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@Promote", Promotecombo.Text);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving duration data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetCurrentTerm()
        {
            try
            {
                // First try to get from the current Termcombo selection
                if (!string.IsNullOrWhiteSpace(Termcombo.Text))
                {
                    return Termcombo.Text;
                }

                // Fallback to database
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string query = "SELECT TOP 1 Term FROM Duration WHERE Term IS NOT NULL ORDER BY DurationID DESC";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();
                        return result?.ToString() ?? "1st Term";
                    }
                }
            }
            catch (Exception)
            {
                return "1st Term"; // Default fallback
            }
        }

        private string GetCurrentYear()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(YearCombo.Text))
                {
                    return YearCombo.Text;
                }

                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string query = "SELECT TOP 1 Year FROM Duration WHERE Year IS NOT NULL ORDER BY DurationID DESC";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();
                        return result?.ToString() ?? "2025";
                    }
                }
            }
            catch (Exception)
            {
                return "2025"; // Default fallback
            }
        }

        private string GetNextTermBegins()
        {
            try
            {
                // First try to get from the current DateTimePicker1 value
                return DateTimePicker1.Value.ToString("dd/MM/yyyy");
            }
            catch (Exception)
            {
                return DateTime.Now.AddMonths(3).ToString("dd/MM/yyyy"); // Default fallback
            }
        }

        private string GetPromotedTo()
        {
            try
            {
                // First try to get from the current Promotecombo selection
                if (!string.IsNullOrWhiteSpace(Promotecombo.Text))
                {
                    return Promotecombo.Text;
                }

                // Fallback to database
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string query = "SELECT TOP 1 Promote FROM Duration WHERE Promote IS NOT NULL ORDER BY DurationID DESC";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        object result = cmd.ExecuteScalar();
                        return result?.ToString() ?? "Basic 1";
                    }
                }
            }
            catch (Exception)
            {
                return "Basic 1"; // Default fallback
            }
        }

        private (string DOB, string ParentContact, string Sex) GetStudentDetails(string studentName, string className)
        {
            string dob = "N/A";
            string parentContact = "N/A";
            string sex = "N/A";
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string query = @"
                SELECT TOP 1 
                    ISNULL(DOB, '') AS DOB, 
                    ISNULL(ParentCon, '') AS ParentContact, 
                    ISNULL(Sex, '') AS Sex
                FROM Student
                WHERE UPPER(RTRIM(LTRIM(StudentName))) = UPPER(RTRIM(LTRIM(@StudentName)))
                  AND UPPER(RTRIM(LTRIM(Class))) = UPPER(RTRIM(LTRIM(@Class)))
            ";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentName", studentName.Trim());
                        cmd.Parameters.AddWithValue("@Class", className.Trim());
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                dob = string.IsNullOrWhiteSpace(reader["DOB"].ToString()) ? "N/A" : reader["DOB"].ToString();
                                parentContact = string.IsNullOrWhiteSpace(reader["ParentContact"].ToString()) ? "N/A" : reader["ParentContact"].ToString();
                                sex = string.IsNullOrWhiteSpace(reader["Sex"].ToString()) ? "N/A" : reader["Sex"].ToString();
                            }
                        }
                    }
                }
            }
            catch { }
            return (dob, parentContact, sex);
        }
        private string FormatDateOnly(string dob)
        {
            if (DateTime.TryParse(dob, out DateTime dt))
                return dt.ToString("dd/MM/yyyy");
            return dob;
        }

        private void PrintStudentReportContent(PrintPageEventArgs e, string studentName, string className)
        {
            // This method draws a complete report card for a single student on the current page.
            // It should be called once per student, and each student's report will be on a separate page.
            // The method uses the yPos variable to track vertical positioning and ensures content fits within page boundaries.

            // Fetch student data
            string Class = className; // Use the passed className parameter
            string Position = string.Empty;
            var details = GetStudentDetails(studentName, className);
            string dob = details.DOB;
            string parentContact = details.ParentContact;
            string sex = details.Sex;

            // First try to get position from StudentSummary table (updated positions)
            using (SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
            {
                string positionQuery = "SELECT Position FROM StudentSummary WHERE StudentName = @StudentName AND Class = @Class";
                SqlCommand positionCommand = new SqlCommand(positionQuery, connection);
                positionCommand.Parameters.AddWithValue("@StudentName", studentName);
                positionCommand.Parameters.AddWithValue("@Class", className ?? "");
                connection.Open();

                object positionResult = positionCommand.ExecuteScalar();
                if (positionResult != null)
                {
                    Position = positionResult.ToString();
                }
                else
                {
                    // Fallback to StudentScores table if not found in StudentSummary
                    string fallbackQuery = "SELECT TOP 1 Class, Position FROM StudentScores WHERE StudentName = @StudentName ORDER BY StudentID DESC";
                    SqlCommand fallbackCommand = new SqlCommand(fallbackQuery, connection);
                    fallbackCommand.Parameters.AddWithValue("@StudentName", studentName);
                    SqlDataReader reader = fallbackCommand.ExecuteReader();
                    if (reader.Read())
                    {
                        Class = reader["Class"].ToString();
                        Position = reader["Position"].ToString();
                    }
                }
            }

            // Fetch updated student scores
            DataTable studentScores = new DataTable();
            using (SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
            {
                string query =
                    "WITH Ranked AS ( " +
                    "  SELECT *, ROW_NUMBER() OVER (PARTITION BY Subject ORDER BY StudentID DESC) AS rn " +
                    "  FROM StudentScores " +
                    "  WHERE StudentName = @StudentName AND Class = @Class " +
                    "    AND UPPER(REPLACE(REPLACE(REPLACE([Term], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Term, CHAR(160), ''), ' ', ''), CHAR(9), '')) " +
                    "    AND UPPER(REPLACE(REPLACE(REPLACE([Year], CHAR(160), ''), ' ', ''), CHAR(9), '')) = UPPER(REPLACE(REPLACE(REPLACE(@Year, CHAR(160), ''), ' ', ''), CHAR(9), '')) " +
                    ") " +
                    "SELECT Subject, ClassScore, ExamScore, TotalScore, Position, Grades, Remarks, Class FROM Ranked WHERE rn = 1 " +
                    "ORDER BY CASE LTRIM(RTRIM(Subject)) " +
                    "WHEN 'English' THEN 1 " +
                    "WHEN 'Mathematics' THEN 2 " +
                    "WHEN 'Integrated Science' THEN 3 " +
                    "WHEN 'R.M.E' THEN 4 " +
                    "WHEN 'Computing' THEN 5 " +
                    "WHEN 'OWOP' THEN 6 " +
                    "WHEN 'History' THEN 7 " +
                    "WHEN 'Creative Arts' THEN 8 " +
                    "WHEN 'Asante Twi' THEN 9 " +
                    "WHEN 'Numeracy' THEN 10 " +
                    "WHEN 'Literacy' THEN 11 " +
                    "WHEN 'Writing' THEN 12 " +
                    "WHEN 'Language Literacy' THEN 13 " +
                    "ELSE 999 END, LTRIM(RTRIM(Subject))";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@StudentName", studentName);
                command.Parameters.AddWithValue("@Class", Class);
                string selectedTermPrint = GetCurrentTerm()?.Trim() ?? string.Empty;
                string selectedYearPrint = GetCurrentYear()?.Trim() ?? string.Empty;
                command.Parameters.AddWithValue("@Term", selectedTermPrint);
                command.Parameters.AddWithValue("@Year", selectedYearPrint);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(studentScores);
            }


            // Printing logic from your original code starts here
            Graphics graphics = e.Graphics;
            string imagePath = Path.Combine(Application.StartupPath, "crest-lib.png");

            // Reset drawing coordinates to start from the top of the page
            float yPos = 20; // Start from top of page

            try
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Image logo = Image.FromFile(imagePath);
                int logoWidth = 100, logoHeight = 100;
                int logoX = (e.PageBounds.Width - logoWidth) / 2;
                int logoY = (int)yPos;
                graphics.DrawImage(logo, new Rectangle(logoX, logoY, logoWidth, logoHeight));
                yPos += logoHeight + 20;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading logo: " + ex.Message);
            }

            Font titleFont = new Font("Times New Roman", 17, FontStyle.Bold);
            Font headerFont = new Font("Times New Roman", 11, FontStyle.Regular);
            Font subHeaderFont = new Font("Times New Roman", 11, FontStyle.Bold);
            Font contentFont = new Font("Times New Roman", 11, FontStyle.Regular);
            Brush blackBrush = Brushes.Black;
            Brush greenBrush = new SolidBrush(Color.Black);

            string title = "LIBERTY EDUCATIONAL COMPLEX ";
            SizeF titleSize = graphics.MeasureString(title, titleFont);
            graphics.DrawString(title, titleFont, blackBrush, (e.PageBounds.Width - titleSize.Width) / 2, yPos);
            yPos += titleSize.Height + 10;

            string address = "Address: BOX 397 TECHIMAN";
            string location = "Location: NEW OYINASE";
            string telephone = "Telephone: 0247652796, 0546552529";
            string email = "Email: Liberty24@gmail.com";
            string noonroll = "No. On Roll:";
            string currentTerm = GetCurrentTerm();
            string nextTermBegins = GetNextTermBegins();
            string promotedTo = GetPromotedTo();

            string term = $"Term: {currentTerm}";
            string nextterm = $"Next Term Begins: {nextTermBegins}";
            string promoted = $"Promoted to: {promotedTo}";

            graphics.DrawString(address, headerFont, blackBrush, 20, yPos);
            yPos += 20;
            graphics.DrawString(location, headerFont, blackBrush, 20, yPos);
            yPos += 20;
            graphics.DrawString(telephone, headerFont, blackBrush, e.PageBounds.Width - 260, yPos - 40);
            graphics.DrawString(email, headerFont, blackBrush, e.PageBounds.Width - 280, yPos - 20);
            yPos += 20;
            graphics.DrawString(term, headerFont, blackBrush, e.PageBounds.Width - 252, yPos + 40);
            graphics.DrawString(nextterm, headerFont, blackBrush, e.PageBounds.Width - 252, yPos + 80);
            graphics.DrawString(promoted, headerFont, blackBrush, e.PageBounds.Width - 252, yPos + 120);
            graphics.DrawString(noonroll, headerFont, blackBrush, 20, yPos + 120);

            string reportHeader = "Student's Terminal Report";
            SizeF reportHeaderSize = graphics.MeasureString(reportHeader, subHeaderFont);
            graphics.DrawString(reportHeader, subHeaderFont, greenBrush, (e.PageBounds.Width - reportHeaderSize.Width) / 2, yPos + 10);
            yPos += 60;

            // Draw student info section (add DOB, Parent Contact, Sex)
            graphics.DrawString($"Name: {studentName}", headerFont, blackBrush, 20, yPos);
            yPos += 20;
            graphics.DrawString($"Sex: {sex}", headerFont, blackBrush, 20, yPos);
            yPos += 20;
            graphics.DrawString($"Class: {className}", headerFont, blackBrush, 20, yPos);
            yPos += 40;
            graphics.DrawString($"Date of Birth: {FormatDateOnly(dob)}", headerFont, blackBrush, 20, yPos);
            yPos += 50;
            graphics.DrawString($"Parent Contact: {parentContact}", headerFont, blackBrush, 20, yPos);
            graphics.DrawString($"Position In Class: {Position}", headerFont, blackBrush, e.PageBounds.Width - 252, yPos - 88);
            yPos += 150;

            string[] displayHeaders = { "Subject", "ClassScore(50%)", "ExamScore(50%)", "TotalScore(100%)", "Position", "Grades", "Remarks" };
            string[] dataKeys = { "Subject", "ClassScore", "ExamScore", "TotalScore", "Position", "Grades", "Remarks" };
            float xPos = 40;
            float[] columnWidths = { 129, 118, 118, 120, 80, 70, 100 };
            for (int i = 0; i < displayHeaders.Length; i++)
            {
                graphics.FillRectangle(Brushes.LightGray, xPos, yPos, columnWidths[i], 30);
                graphics.DrawRectangle(Pens.Black, xPos, yPos, columnWidths[i], 30);
                graphics.DrawString(displayHeaders[i], headerFont, blackBrush, xPos + 5, yPos + 5);
                xPos += columnWidths[i];
            }

            yPos += 30;
            int totalScoreSum = 0;

            foreach (DataRow row in studentScores.Rows)
            {
                if (row[0].ToString().Trim().ToUpper() == "TOTAL")
                    continue;
                xPos = 40;
                for (int i = 0; i < displayHeaders.Length; i++)
                {
                    string cellValue = row[i].ToString();
                    if (i == 3 && int.TryParse(cellValue, out int score))
                    {
                        totalScoreSum += score;
                    }

                    graphics.DrawRectangle(Pens.Black, xPos, yPos, columnWidths[i], 30);
                    graphics.DrawString(cellValue, contentFont, blackBrush, xPos + 5, yPos + 5);
                    xPos += columnWidths[i];
                }
                yPos += 30;
            }

            // Draw TOTAL row
            xPos = 40;
            for (int i = 0; i < dataKeys.Length; i++)
            {
                string cellValue = "";
                if (dataKeys[i] == "Subject")
                    cellValue = "TOTAL";
                else if (dataKeys[i] == "TotalScore")
                    cellValue = totalScoreSum.ToString();
                graphics.DrawRectangle(Pens.Black, xPos, yPos, columnWidths[i], 30);
                graphics.DrawString(cellValue, contentFont, blackBrush, xPos + 5, yPos + 5);
                xPos += columnWidths[i];
            }

            yPos += 30;
            // Additional Information
            string additionalInfo = "                                                                  \n" +
                                         "                                                                  \n" +
                                         "                                                                  \n" +
                                        "Attendance: __________________________ Out of___________________________82_______________________________  \n" +

                                        "                                                                  \n" +
                                        "Conduct: _______________________________________                Attitude: _______________________________________\n" +
                                        "\n" +
                                        "Headmaster's Remarks: _______________________________________________                                                                  \n" +
                                        "\n" +

                                        "                                                                  \n" +
                                        "                                                  " + "                                                                                          Signature: ________________________";
            graphics.DrawString(additionalInfo, contentFont, blackBrush, 20, yPos + 50);
        }
        private void PrintStudentReport1(string studentName, string className)
        {
            // The previous implementation is refactored.
            // You should now use PrintClassReports to handle printing.
            // If you still need to print a single report, you can use the code below.
            // This method is now only for single-student prints.
            studentsToPrint.Clear();
            studentsToPrint.Add(studentName);
            currentPrintingClass = className;
            currentStudentIndex = 0;

            printDocument.PrintPage -= printDocument1_PrintPage_1;
            printDocument.PrintPage += new PrintPageEventHandler(printDocument_PrintPage_Multi);

            PrintPreviewDialog previewDialog = new PrintPreviewDialog { Document = printDocument };
            previewDialog.ShowDialog();
        }
        private void printDocument_PrintPage_Multi(object sender, PrintPageEventArgs e)
        {
            // This method handles printing multiple report cards, one per page.
            // It iterates through the studentsToPrint list and calls PrintStudentReportContent for each student.
            // Each student's report card is drawn on a separate page.

            // Check if there are more students to print
            if (currentStudentIndex < studentsToPrint.Count)
            {
                string studentName = studentsToPrint[currentStudentIndex];

                // Clear the page first to ensure clean printing
                e.Graphics.Clear(Color.White);

                // This is where we call the logic that draws the report card for a single student
                PrintStudentReportContent(e, studentName, currentPrintingClass);

                // Move to the next student
                currentStudentIndex++;

                // Tell the PrintDocument that there are more pages to print
                e.HasMorePages = currentStudentIndex < studentsToPrint.Count;
            }
            else
            {
                // No more students, reset for the next print job
                currentStudentIndex = 0;
                e.HasMorePages = false;
            }
        }

        private void PrintClassReports(string className)

        {
            studentsToPrint = GetStudentsByClass(className);
            currentPrintingClass = className;
            currentStudentIndex = 0;
            EnsureCountersTableExists();

            if (studentsToPrint.Count == 0)
            {
                MessageBox.Show($"No students found for the class: {className}", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Set up the PrintDocument's PrintPage event handler
            // We will use a new handler to manage multiple pages
            printDocument.PrintPage -= printDocument1_PrintPage_1; // Unsubscribe the single-report handler
            printDocument.PrintPage += new PrintPageEventHandler(printDocument_PrintPage_Multi);

            PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog();
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.ShowDialog();

            MessageBox.Show($"Generated {studentsToPrint.Count} report cards for {className}.", "Bulk Print Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            /*  List<(int StudentId, string StudentName)> students = new List<(int, string)>();
              DataTable studentScores = new DataTable();
              Dictionary<string, string> studentPositions = new Dictionary<string, string>();

              using (SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
              {
                  try
                  {
                      connection.Open();

                      // Get all students in the class
                      string query = "SELECT DISTINCT StudentID, StudentName FROM StudentScores WHERE Class = @Class";
                      using (SqlCommand command = new SqlCommand(query, connection))
                      {
                          command.Parameters.AddWithValue("@Class", className);
                          using (SqlDataReader reader = command.ExecuteReader())
                          {
                              while (reader.Read())
                              {
                                  students.Add((Convert.ToInt32(reader["StudentID"]), reader["StudentName"].ToString()));
                              }
                          }
                      }

                      // Get position data from StudentSummary
                      string positionQuery = "SELECT StudentName, Position FROM StudentSummary WHERE Class = @Class";
                      using (SqlCommand command = new SqlCommand(positionQuery, connection))
                      {
                          command.Parameters.AddWithValue("@Class", className);
                          using (SqlDataReader reader = command.ExecuteReader())
                          {
                              while (reader.Read())
                              {
                                  string studentName = reader["StudentName"].ToString();
                                  string position = reader["Position"].ToString();
                                  studentPositions[studentName] = position;
                              }
                          }
                      }

                      // Get all scores for the class
                      string scoreQuery = "SELECT Subject, ClassScore, ExamScore, TotalScore, Position, Grades, Remarks, Class, StudentID, StudentName FROM StudentScores WHERE Class = @Class";
                      using (SqlCommand command = new SqlCommand(scoreQuery, connection))
                      {
                          command.Parameters.AddWithValue("@Class", className);
                          using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                          {
                              adapter.Fill(studentScores);
                          }
                      }
                  }
                  catch (Exception ex)
                  {
                      MessageBox.Show($"Error fetching data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                      return;
                  }
              }

              if (students.Count == 0)
              {
                  MessageBox.Show($"No students found in class {className}.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                  return;
              }

              PrintDocument printDocument = new PrintDocument();
              int currentStudentIndex = 0;

              printDocument.PrintPage += (sender, e) =>
              {
                  try
                  {
                      Graphics graphics = e.Graphics;
                      graphics.SmoothingMode = SmoothingMode.HighQuality;

                      if (currentStudentIndex >= students.Count)
                      {
                          e.HasMorePages = false;
                          return;
                      }

                      Font titleFont = new Font("Times New Roman", 18, FontStyle.Bold);
                      Font headerFont = new Font("Times New Roman", 12, FontStyle.Regular);
                      Font subHeaderFont = new Font("Times New Roman", 12, FontStyle.Bold);
                      Font contentFont = new Font("Times New Roman", 11, FontStyle.Regular);
                      Brush blackBrush = Brushes.Black;
                      Brush greenBrush = Brushes.Black;

                      var student = students[currentStudentIndex];
                      var scores = studentScores.AsEnumerable()
                          .Where(r => r.Field<int>("StudentID") == student.StudentId)
                          .ToList();

                      float yPos = 250;

                      // Draw logo
                      try
                      {
                          string imagePath = Path.Combine(Application.StartupPath, "crest-lib.png");
                          Image logo = Image.FromFile(imagePath);
                          int logoWidth = 100, logoHeight = 100;
                          int logoX = (e.PageBounds.Width - logoWidth) / 2;
                          int logoY = 50;
                          graphics.DrawImage(logo, new Rectangle(logoX, logoY, logoWidth, logoHeight));
                      }
                      catch (Exception )
                      {
                          // Logo not found, continue without it
                      }

                      // Draw header
                      string title = "LIBERTY EDUCATIONAL COMPLEX";
                      SizeF titleSize = graphics.MeasureString(title, titleFont);
                      graphics.DrawString(title, titleFont, blackBrush, (e.PageBounds.Width - titleSize.Width) / 2, 20);

                      // Draw address and contact info
                      graphics.DrawString("Address: BOX 397 TECHIMAN", headerFont, blackBrush, 20, 60);
                      graphics.DrawString("Location: NEW OYINASE", headerFont, blackBrush, 20, 80);
                      graphics.DrawString("Telephone: 0247652796, 0546552529", headerFont, blackBrush, e.PageBounds.Width - 260, 60);
                      graphics.DrawString("Email: Liberty24@gmail.com", headerFont, blackBrush, e.PageBounds.Width - 280, 80);

                      // Draw report header
                      string reportHeader = "Student's Terminal Report";
                      SizeF reportHeaderSize = graphics.MeasureString(reportHeader, subHeaderFont);
                      graphics.DrawString(reportHeader, subHeaderFont, greenBrush, (e.PageBounds.Width - reportHeaderSize.Width) / 2, 165);

                      // Draw student info
                      graphics.DrawString($"Student ID: {student.StudentId}", headerFont, blackBrush, 20, yPos);
                      yPos += 20;
                      graphics.DrawString($"Name: {student.StudentName}", headerFont, blackBrush, 20, yPos);
                      yPos += 20;
                      graphics.DrawString($"Class: {className}", headerFont, blackBrush, 20, yPos);
                      yPos += 20;

                      // Get position from StudentSummary or fallback to StudentScores
                      string studentPosition = studentPositions.ContainsKey(student.StudentName) 
                          ? studentPositions[student.StudentName] 
                          : scores.FirstOrDefault()?["Position"]?.ToString() ?? "N/A";
                      graphics.DrawString($"Position In Class: {studentPosition}", headerFont, blackBrush, e.PageBounds.Width - 252, yPos - 60);

                      // Draw table headers
                      string[] headers = { "Subject", "ClassScore(50%)", "ExamScore(50%)", "TotalScore(100%)", "Position", "Grades", "Remarks" };
                      float[] colWidths = { 129, 118, 118, 120, 80, 70, 100 };
                      float xPos = 40;
                      yPos += 40;

                      for (int i = 0; i < headers.Length; i++)
                      {
                          graphics.FillRectangle(Brushes.LightGray, xPos, yPos, colWidths[i], 30);
                          graphics.DrawRectangle(Pens.Black, xPos, yPos, colWidths[i], 30);
                          graphics.DrawString(headers[i], headerFont, blackBrush, xPos + 5, yPos + 5);
                          xPos += colWidths[i];
                      }

                      yPos += 30;
                      float totalScoreSum = 0;

                      foreach (var row in scores)
                      {
                          if (row["Subject"].ToString().Trim().ToUpper() == "TOTAL") continue;

                          xPos = 40;
                          for (int j = 0; j < headers.Length; j++)
                          {
                              string value = row[j]?.ToString() ?? "N/A";
                              if (j == 3 && float.TryParse(value, out float score))
                                  totalScoreSum += score;

                              graphics.DrawRectangle(Pens.Black, xPos, yPos, colWidths[j], 30);
                              graphics.DrawString(value, contentFont, blackBrush, xPos + 5, yPos + 5);
                              xPos += colWidths[j];
                          }
                          yPos += 30;
                      }

                      // Draw TOTAL row
                      xPos = 40;
                      for (int i = 0; i < headers.Length; i++)
                      {
                          string value = (i == 0) ? "TOTAL" : (i == 3 ? totalScoreSum.ToString() : "");
                          graphics.DrawRectangle(Pens.Black, xPos, yPos, colWidths[i], 30);
                          graphics.DrawString(value, contentFont, blackBrush, xPos + 5, yPos + 5);
                          xPos += colWidths[i];
                      }

                      yPos += 50;

                      // Draw additional info
                      string additional = "                                                                  \n" +
                                           "                                                                  \n" +
                                           "                                                                  \n" +
                                          "Attendance: __________________________ Out of___________________________82_______________________________  \n" +

                                          "                                                                  \n" +
                                          "Conduct: _______________________________________                Attitude: _______________________________________\n" +
                                          "\n" +
                                          "Headmaster's Remarks: _______________________________________________                                                                  \n" +
                                          "\n" +

                                          "                                                                  \n" +
                                          "                                                  " + "                                                                                          Signature: ________________________";

                      graphics.DrawString(additional, contentFont, blackBrush, 20, yPos);

                      // Move to next student
                      currentStudentIndex++;
                      e.HasMorePages = currentStudentIndex < students.Count;
                  }
                  catch (Exception ex)
                  {
                      MessageBox.Show($"Print Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                      e.HasMorePages = false;
                  }
              };

              PrintPreviewDialog previewDialog = new PrintPreviewDialog { Document = printDocument };
              previewDialog.ShowDialog();

              MessageBox.Show($"Generated {students.Count} report cards for class {className}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);*/



        }

        private void EnsureCountersTableExists()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string checkTableQuery = @"SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Counters'";
                    using (SqlCommand cmd = new SqlCommand(checkTableQuery, con))
                    {
                        int exists = (int)cmd.ExecuteScalar();
                        if (exists == 0)
                        {
                            string createSql = @"CREATE TABLE Counters (CounterID INT IDENTITY(1,1) PRIMARY KEY, CounterName NVARCHAR(50) NOT NULL UNIQUE, CounterValue INT NOT NULL DEFAULT 0);
INSERT INTO Counters (CounterName, CounterValue) VALUES ('ReportsPrinted', 0),('TotalStudents', 0),('TotalUsers', 0);";
                            using (SqlCommand create = new SqlCommand(createSql, con))
                            {
                                create.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void IncrementReportsPrinted(int amount)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string sql = "UPDATE Counters SET CounterValue = CounterValue + @Amt WHERE CounterName = 'ReportsPrinted'";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@Amt", amount);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        private void UpdateAdminCountersUI()
        {
            try
            {
                foreach (Form form in Application.OpenForms)
                {
                    if (string.Equals(form.GetType().Name, "Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        var method = form.GetType().GetMethod("RefreshCounters", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                        method?.Invoke(form, null);
                        break;
                    }
                }
            }
            catch { }
        }



        private void btnPrintClassReports_Click(object sender, EventArgs e)
        {
            // Make sure a class is selected
            if (ClassCombo.SelectedItem == null)
            {
                MessageBox.Show("Please select a class to print reports.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedClass = ClassCombo.SelectedItem.ToString();

            // Get the number of students in the class for counter increment
            int studentCount = GetStudentsByClass(selectedClass).Count;

            // Refresh positions for the selected class before printing
            RefreshPositionsForClass(selectedClass);

            // Increment report counter by the number of students in the class
            IncrementReportsPrinted(studentCount);

            PrintClassReports(selectedClass);
        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        /// <summary>
        /// Example method to demonstrate how to use the UpdateStudentName functionality
        /// You can call this method from a button click event or integrate it into your existing UI
        /// </summary>
        private void DemonstrateStudentNameUpdate()
        {
            // Example 1: Update by name (if you know the exact current name)
            // UpdateStudentName("Yaw", "Yaw Prince", "Basic 1");

            // Example 2: Update by StudentID (more reliable)
            // UpdateStudentNameByID(1, "Yaw Prince");

            // Example 3: Show a dialog to get user input
            ShowStudentNameUpdateDialog();
        }

        /// <summary>
        /// Shows a dialog for updating student names
        /// This provides a user-friendly way to update student names
        /// </summary>
        private void ShowStudentNameUpdateDialog()
        {
            try
            {
                // Create a simple form for updating student names
                Form updateForm = new Form
                {
                    Text = "Update Student Name",
                    Size = new Size(400, 300),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                // Create controls
                Label lblCurrentName = new Label
                {
                    Text = "Current Student Name:",
                    Location = new Point(20, 20),
                    Size = new Size(150, 20)
                };

                TextBox txtCurrentName = new TextBox
                {
                    Location = new Point(180, 20),
                    Size = new Size(180, 20)
                };

                Label lblNewName = new Label
                {
                    Text = "New Student Name:",
                    Location = new Point(20, 60),
                    Size = new Size(150, 20)
                };

                TextBox txtNewName = new TextBox
                {
                    Location = new Point(180, 60),
                    Size = new Size(180, 20)
                };

                Label lblClass = new Label
                {
                    Text = "Class (Optional):",
                    Location = new Point(20, 100),
                    Size = new Size(150, 20)
                };

                ComboBox cboClass = new ComboBox
                {
                    Location = new Point(180, 100),
                    Size = new Size(180, 20),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };

                // Load classes into combo box
                LoadClassesIntoComboBox(cboClass);

                Button btnUpdate = new Button
                {
                    Text = "Update Student Name",
                    Location = new Point(180, 140),
                    Size = new Size(120, 30)
                };

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(300, 140),
                    Size = new Size(80, 30)
                };

                // Add event handlers
                btnUpdate.Click += (sender, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtCurrentName.Text.Trim()))
                    {
                        MessageBox.Show("Please enter the current student name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtNewName.Text.Trim()))
                    {
                        MessageBox.Show("Please enter the new student name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string currentName = txtCurrentName.Text.Trim();
                    string newName = txtNewName.Text.Trim();
                    string className = cboClass.SelectedItem?.ToString();

                    // Perform the update
                    bool success = UpdateStudentName(currentName, newName, className);
                    if (success)
                    {
                        updateForm.Close();
                    }
                };

                btnCancel.Click += (sender, e) => updateForm.Close();

                // Add controls to form
                updateForm.Controls.AddRange(new Control[]
                {
                    lblCurrentName, txtCurrentName,
                    lblNewName, txtNewName,
                    lblClass, cboClass,
                    btnUpdate, btnCancel
                });

                // Show the form
                updateForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error showing update dialog: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads available classes into a ComboBox
        /// </summary>
        /// <param name="cboClass">The ComboBox to populate</param>
        private void LoadClassesIntoComboBox(ComboBox cboClass)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();
                    string query = "SELECT DISTINCT Class FROM Student ORDER BY Class";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            cboClass.Items.Add(""); // Empty option
                            while (reader.Read())
                            {
                                cboClass.Items.Add(reader["Class"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Silently handle errors
                Console.WriteLine($"Error loading classes: {ex.Message}");
            }
        }
        //StudentScores values(StudentID, StudentName, Class, Subject, ClassScore, ExamScore, TotalScore, Position, Grades, Remarks)

        private void ConfigureDataGridViewColumns()
        {
            try
            {
                // Wait for the DataGridView to be populated
                if (dataGridView1.Columns.Count > 0)
                {
                    // Find the StudentID column and change its header text
                    foreach (DataGridViewColumn column in dataGridView1.Columns)
                    {
                        if (column.Name == "StudentID" || column.DataPropertyName == "StudentID")
                        {
                            column.HeaderText = "Score-ID";
                            break;
                        }
                    }
                }
            }
            catch (Exception )
            {
                // Silently handle any errors during column configuration
                // This prevents the method from breaking the main functionality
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
        public bool UpdateStudentName(string oldStudentName, string newStudentName, string className = null)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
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

                            // Refresh the DataGridView to show updated data
                            btnViewExams_Click_1(null, null);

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

        /// <summary>
        /// Updates a student name by StudentID (more reliable method)
        /// This method uses StudentID as the primary key for updates
        /// </summary>
        /// <param name="studentID">The StudentID to update</param>
        /// <param name="newStudentName">The new student name to set</param>
        /// <returns>True if update was successful, false otherwise</returns>
        public bool UpdateStudentNameByID(int studentID, string newStudentName)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\qqq.mdf;Integrated Security=True"))
                {
                    con.Open();

                    // First, get the current student name for logging
                    string currentNameQuery = "SELECT StudentName FROM Student WHERE StudentID = @StudentID";
                    string currentName = "";

                    using (SqlCommand currentNameCmd = new SqlCommand(currentNameQuery, con))
                    {
                        currentNameCmd.Parameters.AddWithValue("@StudentID", studentID);
                        object result = currentNameCmd.ExecuteScalar();
                        if (result != null)
                        {
                            currentName = result.ToString();
                        }
                        else
                        {
                            MessageBox.Show($"Student with ID {studentID} not found.", "Student Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }

                    // Begin transaction
                    using (SqlTransaction transaction = con.BeginTransaction())
                    {
                        try
                        {
                            int studentRowsAffected = 0;
                            int studentScoresRowsAffected = 0;

                            // Step 1: Update the Student table
                            string updateStudentQuery = "UPDATE Student SET StudentName = @NewStudentName WHERE StudentID = @StudentID";
                            using (SqlCommand updateStudentCmd = new SqlCommand(updateStudentQuery, con, transaction))
                            {
                                updateStudentCmd.Parameters.AddWithValue("@NewStudentName", newStudentName);
                                updateStudentCmd.Parameters.AddWithValue("@StudentID", studentID);

                                studentRowsAffected = updateStudentCmd.ExecuteNonQuery();
                                if (studentRowsAffected == 0)
                                {
                                    throw new Exception("No records were updated in Student table.");
                                }
                            }

                            // Step 2: Update all matching records in StudentScores table
                            string updateStudentScoresQuery = "UPDATE StudentScores SET StudentName = @NewStudentName WHERE StudentID = @StudentID";
                            using (SqlCommand updateStudentScoresCmd = new SqlCommand(updateStudentScoresQuery, con, transaction))
                            {
                                updateStudentScoresCmd.Parameters.AddWithValue("@NewStudentName", newStudentName);
                                updateStudentScoresCmd.Parameters.AddWithValue("@StudentID", studentID);

                                studentScoresRowsAffected = updateStudentScoresCmd.ExecuteNonQuery();

                                // Log the update results
                                string message = $"Student name updated successfully!\n\n" +
                                               $"Student table: {studentRowsAffected} record(s) updated\n" +
                                               $"StudentScores table: {studentScoresRowsAffected} record(s) updated\n\n" +
                                               $"'{currentName}' → '{newStudentName}'";

                                MessageBox.Show(message, "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            // Commit the transaction
                            transaction.Commit();

                            // Refresh the DataGridView to show updated data
                            btnViewExams_Click_1(null, null);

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

       
    }
}
