using SmartLearnConsole.Classes;
using System;
using System.Globalization;

namespace SmartLearnConsole
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            PlatformManager manager = new PlatformManager();

            bool running = true;
            while (running)
            {
                PrintMenu();
                Console.Write("Select an option: ");
                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddUserFlow(manager);
                        break;
                    case "2":
                        CreateCourseFlow(manager);
                        break;
                    case "3":
                        EnrollStudentFlow(manager);
                        break;
                    case "4":
                        UpdateGradeFlow(manager);
                        break;
                    case "5":
                        ApplyDiscountFlow(manager);
                        break;
                    case "6":
                        manager.ShowPolymorphismReport();
                        break;
                    case "7":
                        ShowActivityLogs(manager);
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Exiting program.");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey(true);
                    Console.Clear();
                }
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine("================ SmartLearn Console ================");
            Console.WriteLine("1. Add User (Student / Instructor)");
            Console.WriteLine("2. Create Course (Live / Recorded)");
            Console.WriteLine("3. Enroll Student in Course");
            Console.WriteLine("4. Update Student Grade");
            Console.WriteLine("5. Apply Discount to Course");
            Console.WriteLine("6. Show Comprehensive Report (Polymorphism)");
            Console.WriteLine("7. Show Activity Logs");
            Console.WriteLine("0. Exit");
            Console.WriteLine("==================================================");
        }

        private static void AddUserFlow(PlatformManager manager)
        {
            Console.WriteLine("User type: 1 = Student, 2 = Instructor");
            string? type = Console.ReadLine()?.Trim();

            int id = ReadInt("User ID: ");
            string fullName = ReadNonEmpty("Full Name: ");
            string email = ReadNonEmpty("Email: ");

            try
            {
                if (type == "1")
                {
                    Student student = new Student(id, fullName, email);
                    manager.AddUser(student);
                }
                else if (type == "2")
                {
                    string specialization = ReadNonEmpty("Specialization: ");
                    double baseSalary = ReadDouble("Base Salary: ");
                    Instructor instructor = new Instructor(id, fullName, email, specialization, baseSalary);
                    manager.AddUser(instructor);
                }
                else
                {
                    Console.WriteLine("Invalid user type.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Data error: {ex.Message}");
            }
        }

        private static void CreateCourseFlow(PlatformManager manager)
        {
            Console.WriteLine("Course type: 1 = LiveCourse, 2 = RecordedCourse");
            string? type = Console.ReadLine()?.Trim();

            string code = ReadNonEmpty("Course Code: ");
            string title = ReadNonEmpty("Course Title: ");
            decimal basePrice = ReadDecimal("Base Price: ");
            int instructorId = ReadInt("Instructor ID: ");

            if (!manager.Users.TryGetValue(instructorId, out Person? person) || person is not Instructor instructor)
            {
                Console.WriteLine($"Instructor with ID {instructorId} not found. Add the instructor first.");
                return;
            }

            Course course;
            if (type == "1")
            {
                LiveCourse live = new LiveCourse(code, title, basePrice, instructor)
                {
                    MaxSeats = ReadInt("Max Seats: "),
                    LiveHours = ReadInt("Live Hours: ")
                };
                course = live;
            }
            else if (type == "2")
            {
                RecordedCourse recorded = new RecordedCourse(code, title, basePrice, instructor)
                {
                    TotalVideosCount = ReadInt("Total Videos Count: ")
                };
                course = recorded;
            }
            else
            {
                Console.WriteLine("Invalid course type.");
                return;
            }

            manager.CreateCourse(course, instructorId);
        }

        private static void EnrollStudentFlow(PlatformManager manager)
        {
            int studentId = ReadInt("Student ID: ");
            string courseCode = ReadNonEmpty("Course Code: ");
            manager.EnrollStudentInCourse(studentId, courseCode);
        }

        private static void UpdateGradeFlow(PlatformManager manager)
        {
            int studentId = ReadInt("Student ID: ");
            string courseCode = ReadNonEmpty("Course Code: ");
            double grade = ReadDouble("New Grade (0 - 100): ");
            manager.UpdateStudentGrade(studentId, courseCode, grade);
        }

        private static void ApplyDiscountFlow(PlatformManager manager)
        {
            string courseCode = ReadNonEmpty("Course Code: ");
            decimal percentage = ReadDecimal("Discount Percentage (0 - 100): ");
            manager.ApplyDiscountToCourse(courseCode, percentage);
        }

        private static void ShowActivityLogs(PlatformManager manager)
        {
            Console.WriteLine("=== Activity Logs ===");
            if (manager.ActivityLogs.Count == 0)
            {
                Console.WriteLine("No activity logs recorded yet.");
                return;
            }

            foreach (string log in manager.ActivityLogs)
            {
                Console.WriteLine(log);
            }
        }

        private static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;
                Console.WriteLine("Value cannot be empty.");
            }
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;
                Console.WriteLine("Enter a valid integer.");
            }
        }

        private static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine()?.Trim();
                if (double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) ||
                    double.TryParse(raw, NumberStyles.Any, CultureInfo.CurrentCulture, out value))
                    return value;
                Console.WriteLine("Enter a valid number.");
            }
        }

        private static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine()?.Trim();
                if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value) ||
                    decimal.TryParse(raw, NumberStyles.Any, CultureInfo.CurrentCulture, out value))
                    return value;
                Console.WriteLine("Enter a valid decimal amount.");
            }
        }
    }
}