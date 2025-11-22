-- Add Term and Year columns to StudentScores table
-- This script adds the necessary columns to support chart filtering by term and year

-- Check if Term column exists, if not add it
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StudentScores' AND COLUMN_NAME = 'Term')
BEGIN
    ALTER TABLE StudentScores ADD Term NVARCHAR(20) NULL;
    PRINT 'Term column added to StudentScores table';
END
ELSE
BEGIN
    PRINT 'Term column already exists in StudentScores table';
END

-- Check if Year column exists, if not add it
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StudentScores' AND COLUMN_NAME = 'Year')
BEGIN
    ALTER TABLE StudentScores ADD Year NVARCHAR(4) NULL;
    PRINT 'Year column added to StudentScores table';
END
ELSE
BEGIN
    PRINT 'Year column already exists in StudentScores table';
END

-- Update existing records with default values if columns are newly added
-- Set default term to '1st Term' and default year to '2025' for existing records
UPDATE StudentScores 
SET Term = '1st Term', Year = '2025' 
WHERE Term IS NULL OR Year IS NULL;

PRINT 'Database schema updated successfully for chart functionality';
