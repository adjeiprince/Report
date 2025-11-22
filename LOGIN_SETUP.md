# Login System Setup

## Overview
The login system has been updated to authenticate users against the `qqq.mdf` database and route them to appropriate forms based on their role.

## Database Setup

### 1. Create LoginTable
Run the `CreateLoginTable.sql` script in your database to create the LoginTable with the following structure:

```sql
CREATE TABLE LoginTable (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(50) NOT NULL
)
```

### 2. Insert Login Data
The script will also insert the following login credentials:

| Username | Password | Role |
|----------|----------|------|
| Prince | fini1 | Admin |
| report | report | Teacher |
| admin | admin123 | Admin |
| teacher | teacher123 | Teacher |
| Osman | Osman123 | Admin |
| Mariam | Mariam123 | Admin |
| Gafar | Gafar123 | Admin |
| Broni | Broni123 | Admin |
| Prince | fini | Teacher |
| Project | role | Teacher |

## How to Execute the SQL Script

1. Open SQL Server Management Studio (SSMS)
2. Connect to your LocalDB instance
3. Open the `CreateLoginTable.sql` file
4. Execute the script

Alternatively, you can run it programmatically by:
1. Opening the script in your database management tool
2. Connecting to the `qqq.mdf` database
3. Executing the script

## Login Flow

1. **Form1.cs** (Login Form) - User enters credentials
2. **Authentication** - System checks Username, Password, and Role against LoginTable
3. **Role-based Navigation**:
   - **Admin Role** → Opens `Admin.cs` form
   - **Teacher Role** → Opens `Teacher.cs` form
4. **Main.cs** - Can be accessed later from Admin or Teacher forms as needed

## Features Implemented

- ✅ Database authentication using `qqq.mdf`
- ✅ Role-based form navigation
- ✅ Input validation
- ✅ SQL injection prevention using parameterized queries
- ✅ Error handling and user feedback
- ✅ Form hiding after successful login
- ✅ Reset functionality for all fields

## Testing the Login

You can test the login with any of the credentials above. For example:
- Username: `Prince`, Password: `fini1`, Role: `Admin` → Opens Admin form
- Username: `report`, Password: `report`, Role: `Teacher` → Opens Teacher form

## Security Notes

- Passwords are stored in plain text (consider hashing for production)
- Connection string uses integrated security
- SQL injection is prevented using parameterized queries
- Input validation is implemented on the client side
