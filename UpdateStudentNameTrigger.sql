-- SQL Script to create a trigger for updating StudentName in StudentScores table
-- This trigger will automatically update all occurrences of a student name in StudentScores
-- whenever the corresponding StudentName is updated in the Student table

-- First, check if the trigger already exists and drop it if it does
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'TR_Student_UpdateStudentName')
    DROP TRIGGER TR_Student_UpdateStudentName
GO

-- Create the trigger on the Student table
CREATE TRIGGER TR_Student_UpdateStudentName
ON Student
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if StudentName column was actually updated
    IF UPDATE(StudentName)
    BEGIN
        -- Update all records in StudentScores table where StudentName matches the old value
        UPDATE StudentScores
        SET StudentName = i.StudentName
        FROM StudentScores ss
        INNER JOIN inserted i ON ss.StudentName = i.StudentName
        INNER JOIN deleted d ON i.StudentID = d.StudentID
        WHERE i.StudentName != d.StudentName;
        
        -- Alternative approach: Update by matching StudentID (more reliable)
        UPDATE StudentScores
        SET StudentName = i.StudentName
        FROM StudentScores ss
        INNER JOIN inserted i ON ss.StudentID = i.StudentID
        WHERE i.StudentName != (SELECT StudentName FROM deleted WHERE StudentID = i.StudentID);
    END
END
GO

-- Test the trigger (optional - you can run this to verify it works)
-- First, let's see what we have before the update
-- SELECT 'Before Update:' as Status, StudentID, StudentName FROM Student WHERE StudentName = 'Yaw'
-- SELECT 'Before Update:' as Status, StudentID, StudentName FROM StudentScores WHERE StudentName = 'Yaw'

-- Now update a student name (example)
-- UPDATE Student SET StudentName = 'Yaw Prince' WHERE StudentName = 'Yaw'

-- Check the results after update
-- SELECT 'After Update:' as Status, StudentID, StudentName FROM Student WHERE StudentName = 'Yaw Prince'
-- SELECT 'After Update:' as Status, StudentID, StudentName FROM StudentScores WHERE StudentName = 'Yaw Prince'

PRINT 'Trigger TR_Student_UpdateStudentName created successfully!'
PRINT 'This trigger will automatically update StudentName in StudentScores table when updated in Student table.'
