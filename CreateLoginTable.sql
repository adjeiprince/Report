-- Create LoginTable if it doesn't exist
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='LoginTable' AND xtype='U')
BEGIN
    CREATE TABLE LoginTable (
        ID INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL,
        Password NVARCHAR(100) NOT NULL,
        Role NVARCHAR(50) NOT NULL
    )
END

-- Clear existing data and insert new login data
DELETE FROM LoginTable

-- Insert the login data as provided
INSERT INTO LoginTable (Username, Password, Role) VALUES
('Prince', 'fini1', 'Admin'),
('report', 'report', 'Teacher'),
('admin', 'admin123', 'Admin'),
('teacher', 'teacher123', 'Teacher'),
('Osman', 'Osman123', 'Admin'),
('Mariam', 'Mariam123', 'Admin'),
('Gafar', 'Gafar123', 'Admin'),
('Broni', 'Broni123', 'Admin'),
('Prince', 'fini', 'Teacher'),
('Project', 'role', 'Teacher')

-- Verify the data was inserted correctly
SELECT * FROM LoginTable ORDER BY Role, Username
