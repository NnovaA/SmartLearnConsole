using SmartLearnConsole.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SmartLearnConsole.Classes
{
    public class PlatformManager
    {
        public Dictionary<int, Person> Users { get; } = new Dictionary<int, Person>();
        public Dictionary<string, Course> Courses { get; } = new Dictionary<string, Course>();
        public List<string> ActivityLogs { get; } = new List<string>();

        public void AddUser(Person user)
        {
            if (user is null)
            {
                Console.WriteLine("Cannot add a null user.");
                return;
            }

            if (user.Id <= 0)
            {
                Console.WriteLine("Invalid user ID. ID must be greater than zero.");
                return;
            }

            if (Users.ContainsKey(user.Id))
            {
                Console.WriteLine($"User with ID {user.Id} already exists.");
                return;
            }

            Users.Add(user.Id, user);
            string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Added {user.GetType().Name}: {user.FullName} (ID: {user.Id})";
            ActivityLogs.Add(logMessage);
            Console.WriteLine($"User '{user.FullName}' (ID: {user.Id}) added successfully.");
        }

        public void CreateCourse(Course course, int instructorId)
        {
            if (course is null)
            {
                Console.WriteLine("Cannot create a null course.");
                return;
            }

            if (string.IsNullOrWhiteSpace(course.CourseCode))
            {
                Console.WriteLine("Course code cannot be empty.");
                return;
            }

            if (Courses.ContainsKey(course.CourseCode))
            {
                Console.WriteLine($"Course with code '{course.CourseCode}' already exists.");
                return;
            }

            if (!Users.TryGetValue(instructorId, out Person? user) || user is not Instructor instructor)
            {
                Console.WriteLine($"Instructor with ID {instructorId} was not found in Users.");
                return;
            }

            course.AssignedInstructor = instructor;
            if (!instructor.AssignedCourseCodes.Contains(course.CourseCode))
            {
                instructor.AssignedCourseCodes.Add(course.CourseCode);
            }

            Courses.Add(course.CourseCode, course);
            string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Created {course.GetType().Name}: {course.Title} ({course.CourseCode}) assigned to {instructor.FullName} (ID: {instructor.Id})";
            ActivityLogs.Add(logMessage);
            Console.WriteLine($"Course '{course.Title}' ({course.CourseCode}) created and assigned to {instructor.FullName}.");
        }

        public void EnrollStudentInCourse(int studentId, string courseCode)
        {
            if (!Users.TryGetValue(studentId, out Person? user) || user is not Student student)
            {
                Console.WriteLine($"Student with ID {studentId} was not found.");
                return;
            }

            if (string.IsNullOrWhiteSpace(courseCode) || !Courses.TryGetValue(courseCode, out Course? course))
            {
                Console.WriteLine($"Course with code '{courseCode}' was not found.");
                return;
            }

            if (student.CourseGrades.ContainsKey(courseCode))
            {
                Console.WriteLine($"Student '{student.FullName}' is already enrolled in '{courseCode}'.");
                return;
            }

            if (course is LiveCourse liveCourse)
            {
                int currentEnrolledCount = Users.Values
                    .OfType<Student>()
                    .Count(s => s.CourseGrades.ContainsKey(courseCode));

                if (currentEnrolledCount >= liveCourse.MaxSeats)
                {
                    Console.WriteLine($"No available seats in live course '{courseCode}'.");
                    return;
                }
            }

            student.CourseGrades.Add(courseCode, 0d);

            string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Enrolled {student.FullName} (ID: {student.Id}) in {course.Title} ({courseCode})";
            ActivityLogs.Add(logMessage);
            Console.WriteLine($"Student '{student.FullName}' enrolled in '{course.Title}' ({courseCode}) with initial grade 0.");
        }

        public void UpdateStudentGrade(int studentId, string courseCode, double newGrade)
        {
            if (!Users.TryGetValue(studentId, out Person? user) || user is not Student student)
            {
                Console.WriteLine($"Student with ID {studentId} was not found.");
                return;
            }

            if (string.IsNullOrWhiteSpace(courseCode) || !Courses.TryGetValue(courseCode, out Course? course))
            {
                Console.WriteLine($"Course with code '{courseCode}' was not found.");
                return;
            }

            if (newGrade < 0d || newGrade > 100d)
            {
                Console.WriteLine("Grade must be between 0 and 100.");
                return;
            }

            if (!student.CourseGrades.ContainsKey(courseCode))
            {
                Console.WriteLine($"Student '{student.FullName}' is not enrolled in '{courseCode}'.");
                return;
            }

            double oldGrade = student.CourseGrades[courseCode];
            student.CourseGrades[courseCode] = newGrade;

            string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Updated grade for {student.FullName} (ID: {student.Id}) in {course.Title} ({courseCode}): {oldGrade} -> {newGrade}";
            ActivityLogs.Add(logMessage);
            Console.WriteLine($"Grade for '{student.FullName}' in '{courseCode}' updated from {oldGrade} to {newGrade}.");
        }

        public void ApplyDiscountToCourse(string courseCode, decimal discountPercentage)
        {
            if (string.IsNullOrWhiteSpace(courseCode) || !Courses.TryGetValue(courseCode, out Course? course))
            {
                Console.WriteLine($"Course with code '{courseCode}' was not found.");
                return;
            }

            if (course is not IDiscountable discountableCourse)
            {
                Console.WriteLine($"Course '{course.Title}' ({courseCode}) does not support discounts.");
                return;
            }

            decimal originalPrice = course.CalculateFinalPrice();
            decimal discountedPrice = discountableCourse.ApplyDiscount(discountPercentage);

            string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Applied discount {discountPercentage}% to {course.Title} ({courseCode}): {originalPrice:F2} -> {discountedPrice:F2}";
            ActivityLogs.Add(logMessage);

            Console.WriteLine($"Course: {course.Title} ({courseCode})");
            Console.WriteLine($"Price before discount: {originalPrice:F2}");
            Console.WriteLine($"Price after discount:  {discountedPrice:F2}");
        }

        public void ShowPolymorphismReport()
        {
            Console.WriteLine("=== SmartEdu System - Comprehensive Report ===");

            foreach (Person person in Users.Values)
            {
                if (person is Instructor instructor)
                {
                    Console.WriteLine(
                        $"[Instructor] ID: {instructor.Id} | Name: {instructor.FullName} | Spec: {instructor.Specialization} | Courses: {instructor.AssignedCourseCodes.Count} | Total Salary: {instructor.TotalSalary:F2}"
                    );
                }
                else if (person is Student student)
                {
                    double gpa = student.CourseGrades.Count > 0
                        ? student.CourseGrades.Values.Average()
                        : 0d;

                    string status = gpa > 85d ? "Honor Roll" : "Regular";

                    Console.WriteLine(
                        $"[Student]    ID: {student.Id} | Name: {student.FullName} | Enrolled: {student.CourseGrades.Count} Courses | GPA: {gpa:F2}% | Status: {status}"
                    );
                }
            }

            foreach (Course course in Courses.Values)
            {
                string typeTag = course switch
                {
                    LiveCourse => "[LiveCourse]",
                    RecordedCourse => "[RecCourse]",
                    _ => $"[{course.GetType().Name}]"
                };

                string instructorName = course.AssignedInstructor?.FullName ?? "Unassigned";
                decimal finalPrice = course.CalculateFinalPrice();

                Console.WriteLine(
                    $"{typeTag} Code: {course.CourseCode} | Title: {course.Title} | Instructor: {instructorName} | Final Price: {finalPrice:F2}"
                );
            }

            Console.WriteLine(new string('-', 55));
            Console.WriteLine($"Recent Activity Logs: {ActivityLogs.Count} operations recorded.");
        }
    }
}