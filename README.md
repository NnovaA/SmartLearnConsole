# SmartLearnConsole

A C# console application demonstrating Object-Oriented Programming (OOP) principles, collections, LINQ, interfaces, and polymorphism through an educational platform management system.

## Features

- **User Management (`AddUser`)**: Supports `Student` and `Instructor` profiles with ID validation, duplicate prevention, and activity logging.
- **Course Management (`CreateCourse`)**: Supports `LiveCourse` and `RecordedCourse` creation, instructor assignment, duplicate course code checks, and automatic course code registration on the instructor.
- **Enrollment & Seat Limits (`EnrollStudentInCourse`)**: Enrolls students into courses, prevents duplicate enrollments, checks `LiveCourse` capacity (`MaxSeats`), and initializes grades (`double`).
- **Grade Tracking (`UpdateStudentGrade`)**: Validates grade ranges (`0`–`100`), updates student course grades, and records changes in activity logs.
- **Discounts (`ApplyDiscountToCourse`)**: Applies percentage discounts via `IDiscountable` and reports prices before and after discount.
- **Polymorphic Reporting (`ShowPolymorphismReport`)**: Prints a unified summary report for instructors, students (including GPA and `Honor Roll` status for averages above `85`), courses, and activity log counts.
- **Interactive Console Menu (`Program.cs`)**: Input-validated console loop with `try-catch` and safe `TryParse` helpers.

## Project Structure

```text
SmartLearnConsole/
├── Classes/
│   ├── Course.cs
│   ├── Instructor.cs
│   ├── LiveCourse.cs
│   ├── Person.cs
│   ├── PlatformManager.cs
│   ├── RecordedCourse.cs
│   └── Student.cs
├── Interfaces/
│   ├── IDiscountable.cs
│   └── IReportable.cs
├── Program.cs
└── SmartLearnConsole.csproj
```

## Prerequisites

- .NET SDK (compatible with your `.csproj` target framework, e.g., .NET 9)

## Running the Project

```bash
dotnet restore
dotnet build
dotnet run
```

## Sample Output

```text
=== SmartEdu System - Comprehensive Report ===
[Instructor] ID: 101 | Name: Dr. Ahmad Ali | Spec: Software Engineering | Courses: 2 | Total Salary: 2300.00
[Student]    ID: 501 | Name: Sara Mahmoud | Enrolled: 2 Courses | GPA: 91.50% | Status: Honor Roll
[LiveCourse] Code: CS-101 | Title: C# OOP Mastery | Instructor: Dr. Ahmad Ali | Final Price: 220.00
[RecCourse]  Code: DB-202 | Title: SQL Fundamentals | Instructor: Dr. Ahmad Ali | Final Price: 170.00
-------------------------------------------------------
Recent Activity Logs: 6 operations recorded.
```
