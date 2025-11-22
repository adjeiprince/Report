# Chart Implementation Guide

## Overview
This guide explains how the chart functionality has been implemented to display Basic 1 student performance data based on selected term and year.

## What Has Been Implemented

### 1. Database Schema Updates
- **File**: `AddTermYearToStudentScores.sql` and `UpdateDatabaseForChart.cs`
- **Purpose**: Adds Term and Year columns to the StudentScores table
- **Columns Added**:
  - `Term` (NVARCHAR(20)) - Stores the term (1st Term, 2nd Term, 3rd Term)
  - `Year` (NVARCHAR(4)) - Stores the academic year (2024, 2025, etc.)

### 2. Teacher.cs Chart Functionality
- **File**: `Report/Teacher.cs`
- **Features Added**:
  - Automatic chart data loading when form loads
  - Real-time chart updates when term or year selection changes
  - Database query to fetch Basic 1 student data filtered by term and year
  - Bar chart display with student names on X-axis and total scores on Y-axis

### 3. Main.cs Data Integration
- **File**: `c:\Users\bizlo\Documents\Main.cs`
- **Features**:
  - Term and Year fields are already integrated into save/update operations
  - Data is automatically saved with the selected term and year

## How to Use the Chart Feature

### Step 1: Update Database Schema
1. **Option A**: Run the SQL script manually
   ```sql
   -- Execute AddTermYearToStudentScores.sql in SQL Server Management Studio
   ```

2. **Option B**: Run the C# update program
   ```bash
   # Compile and run the database update program
   csc UpdateDatabaseForChart.cs
   UpdateDatabaseForChart.exe
   ```

### Step 2: Use the Chart Interface
1. **Open Teacher Dashboard**: Launch the Teacher form
2. **Select Term**: Choose from B1term combo box (1st Term, 2nd Term, 3rd Term)
3. **Select Year**: Choose from B1year combo box (2024-2030)
4. **View Chart**: The Bs1Chart will automatically update to show:
   - **X-axis**: Student names from Basic 1 class
   - **Y-axis**: Total scores for each student
   - **Title**: Shows selected term and year

### Step 3: Enter Student Data
1. **Open Main Form**: Click "Print" button in Teacher dashboard
2. **Enter Student Information**: Fill in all required fields including:
   - Student Name
   - Class (Basic 1)
   - Subject
   - Class Score
   - Exam Score
   - **Term** (select from dropdown)
   - **Year** (select from dropdown)
3. **Save Data**: Click Save button
4. **View Chart**: Return to Teacher dashboard to see updated chart

## Chart Features

### Real-time Updates
- Chart automatically refreshes when you change term or year selection
- No need to manually refresh or reload

### Data Filtering
- Only shows Basic 1 students
- Filters by selected term and year
- Shows total scores (sum of all subjects for each student)

### Visual Display
- Bar chart format for easy comparison
- Student names clearly displayed on X-axis
- Total scores shown on Y-axis
- Chart title shows current term and year selection

## Example Usage

### Scenario 1: View 1st Term 2025 Results
1. Select "1st Term" from B1term
2. Select "2025" from B1year
3. Chart shows: Abass (686), Abrampah (691), Adinkrah (707), etc.

### Scenario 2: Compare Different Terms
1. Select "2nd Term" from B1term
2. Keep "2025" selected in B1year
3. Chart updates to show 2nd term results for the same students

### Scenario 3: Compare Different Years
1. Select "1st Term" from B1term
2. Change to "2024" in B1year
3. Chart shows 2024 1st term results

## Technical Details

### Database Query
The chart uses this SQL query to fetch data:
```sql
SELECT 
    StudentName,
    SUM(TotalScore) as TotalSumScore
FROM StudentScores 
WHERE Class = 'Basic 1' 
    AND Term = @Term
    AND Year = @Year
GROUP BY StudentName
ORDER BY TotalSumScore DESC
```

### Chart Configuration
- **Chart Type**: Bar Chart (GunaBarDataset)
- **Data Points**: Student names and their total scores
- **Auto-refresh**: Enabled on combo box changes
- **Error Handling**: Displays error messages if data loading fails

## Troubleshooting

### Chart Not Displaying Data
1. **Check Database**: Ensure Term and Year columns exist
2. **Check Data**: Verify Basic 1 students exist with term/year data
3. **Check Connection**: Ensure database connection is working

### No Data in Chart
1. **Add Student Data**: Enter Basic 1 student records with term/year
2. **Check Filters**: Ensure correct term and year are selected
3. **Verify Class**: Make sure students are in "Basic 1" class

### Chart Errors
1. **Check Guna Charts**: Ensure Guna.Charts.WinForms package is installed
2. **Check References**: Verify all required assemblies are referenced
3. **Check Permissions**: Ensure database access permissions

## Files Modified

1. **Teacher.cs**: Added chart functionality and event handlers
2. **Main.cs**: Already had Term/Year integration (no changes needed)
3. **AddTermYearToStudentScores.sql**: Database schema update script
4. **UpdateDatabaseForChart.cs**: C# program to update database

## Next Steps

1. **Test the Implementation**: Run the application and test chart functionality
2. **Add More Classes**: Extend chart functionality to other classes if needed
3. **Enhance Visuals**: Add more chart types or styling options
4. **Add Export**: Implement chart export to PDF or image formats
