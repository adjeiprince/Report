-- Create Counters table for tracking system statistics
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Counters')
BEGIN
    CREATE TABLE Counters (
        CounterID INT IDENTITY(1,1) PRIMARY KEY,
        CounterName NVARCHAR(50) NOT NULL UNIQUE,
        CounterValue INT NOT NULL DEFAULT 0
    );

    -- Insert default counter values
    INSERT INTO Counters (CounterName, CounterValue) VALUES
    ('ReportsPrinted', 0),
    ('TotalStudents', 0),
    ('TotalUsers', 0);

    PRINT 'Counters table created successfully with default values.';
END
ELSE
BEGIN
    PRINT 'Counters table already exists.';
END
