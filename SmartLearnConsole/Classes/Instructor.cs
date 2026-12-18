using SmartLearnConsole.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnConsole.Classes
{
    public class Instructor : Person, IReportable
    {
        public string Specialization { get; set; }
        public double BaseSalary { get; }
        public List<string> AssignedCourseCodes { get; } = new();
        public double TotalSalary => BaseSalary + (AssignedCourseCodes.Count * 150);
        public Instructor(int id, string fullName, string email, string specialization, double baseSalary) : base(id, fullName, email)
        {
            Specialization = specialization;
            BaseSalary = baseSalary;
        }

        public override string GetRoleDescription()
        {
            return "Instructor";
        }

        public override void DisplayProfile()
        {
            base.DisplayProfile();
            Console.WriteLine($"Role: {GetRoleDescription()}");
            Console.WriteLine($"Specialization: {Specialization}");
            Console.WriteLine($"Base Salary: {BaseSalary:C}");
            Console.WriteLine($"Assigned Courses: {AssignedCourseCodes.Count}");
        }

        public string GenerateSummaryReport()
        {
            Console.WriteLine($"Summary Report for Instructor: {FullName} (ID: {Id})");
            Console.WriteLine($"Specialization: {Specialization}");
            Console.WriteLine($"Base Salary: {BaseSalary}");
            foreach(string subjects in AssignedCourseCodes)
            {
                Console.WriteLine($"Assigned Course: {subjects}");
            }
            return "Instructor";
        }
    }
}
