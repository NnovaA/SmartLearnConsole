using SmartLearnConsole.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SmartLearnConsole.Classes
{
    public class Student : Person, IReportable
    {
        public Dictionary<string, double> CourseGrades { get; } = new();
        public Student(int id, string fullName, string email) : base(id, fullName, email)
        {
        }

        public override string GetRoleDescription()
        {
            return "Student";
        }
        public override void DisplayProfile()
        {
            base.DisplayProfile();
            Console.WriteLine($"Role: {GetRoleDescription()}");
            Console.WriteLine($"Enrolled Courses: {CourseGrades.Count}");
        }

        public string GenerateSummaryReport()
        {
            Console.WriteLine($"Summary Report for Student: {FullName} (ID: {Id})");
            foreach (var subjects in CourseGrades)
            {
                string subName = subjects.Key;
                double subGrade = subjects.Value;
                Console.WriteLine($"Subject: {subName}, Grade: {subGrade}");
            }
            return "Student";
        }
    }
}
