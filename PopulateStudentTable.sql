-- First, ensure the Student table exists with the correct structure
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Student' AND xtype='U')
BEGIN
    CREATE TABLE Student (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        StudentName NVARCHAR(100) NOT NULL,
        Sex NVARCHAR(10) NULL,
        Class NVARCHAR(50) NOT NULL
    )
END

-- Clear existing data from Student table
DELETE FROM Student

-- Insert unique StudentName and Class combinations from StudentScores
-- This will avoid duplicates and only insert each unique student-class combination once
INSERT INTO Student (StudentName, Class)
SELECT DISTINCT StudentName, Class 
FROM StudentScores 
WHERE StudentName IS NOT NULL 
  AND StudentName <> '' 
  AND Class IS NOT NULL 
  AND Class <> ''
ORDER BY StudentName, Class

-- Verify the data was inserted correctly
SELECT 'Student table populated with ' + CAST(COUNT(*) AS VARCHAR(10)) + ' unique student records' AS Result
FROM Student

-- Show the populated data
SELECT Id, StudentName, Sex, Class 
FROM Student 
ORDER BY StudentName, Class
