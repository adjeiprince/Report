using System;
using System.Data.SqlClient;

class UpdateDatabaseForChart
{
    static void Main()
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\bizlo\source\repos\Report\Report\qqq.mdf;Integrated Security=True";
        
        try
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                Console.WriteLine("Connected to database successfully.");

                // Check if Term column exists, if not add it
                string checkTermQuery = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StudentScores' AND COLUMN_NAME = 'Term'";
                using (SqlCommand checkCmd = new SqlCommand(checkTermQuery, connection))
                {
                    int termExists = (int)checkCmd.ExecuteScalar();
                    if (termExists == 0)
                    {
                        string addTermQuery = "ALTER TABLE StudentScores ADD Term NVARCHAR(20) NULL";
                        using (SqlCommand addCmd = new SqlCommand(addTermQuery, connection))
                        {
                            addCmd.ExecuteNonQuery();
                            Console.WriteLine("Term column added successfully.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Term column already exists.");
                    }
                }

                // Check if Year column exists, if not add it
                string checkYearQuery = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StudentScores' AND COLUMN_NAME = 'Year'";
                using (SqlCommand checkCmd = new SqlCommand(checkYearQuery, connection))
                {
                    int yearExists = (int)checkCmd.ExecuteScalar();
                    if (yearExists == 0)
                    {
                        string addYearQuery = "ALTER TABLE StudentScores ADD Year NVARCHAR(4) NULL";
                        using (SqlCommand addCmd = new SqlCommand(addYearQuery, connection))
                        {
                            addCmd.ExecuteNonQuery();
                            Console.WriteLine("Year column added successfully.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Year column already exists.");
                    }
                }

                // Update existing records with default values
                string updateQuery = "UPDATE StudentScores SET Term = '1st Term', Year = '2025' WHERE Term IS NULL OR Year IS NULL";
                using (SqlCommand updateCmd = new SqlCommand(updateQuery, connection))
                {
                    int rowsAffected = updateCmd.ExecuteNonQuery();
                    Console.WriteLine($"Updated {rowsAffected} existing records with default Term and Year values.");
                }

                Console.WriteLine("Database schema updated successfully for chart functionality!");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
