# CSharp-EmployeeManagementApp

### About
This is a simple **Employee Management Application** built using **C# Windows Forms** and **SQL Server**.  
I am a beginner in C# (learning for 1 month), so this project is mainly for practice and learning purposes.

### Features
- Add new employees to the database.
- Delete existing employees.
- Update employee information.
- Search for employees by ID.
- View all employees in a table.

### Technologies Used
- **C# Windows Forms** for the user interface.
- **SQL Server** for the database.
- **ADO.NET** for database connection and operations.

### Learning Goals
- Understanding basic CRUD operations (Create, Read, Update, Delete) in C#.
- Connecting a C# application to SQL Server.
- Handling exceptions and basic form controls.

### Notes
- This is a beginner-level project.
- Please make sure you have SQL Server installed and create a database named `TestDB` with a table called `Emplyes`.
- Table `Emplyes` structure:
```sql
CREATE TABLE Emplyes (
    Emp_ID INT PRIMARY KEY,
    Emp_Name NVARCHAR(50),
    Emp_Address NVARCHAR(100),
    Emp_Salary DECIMAL(10,2)
);
