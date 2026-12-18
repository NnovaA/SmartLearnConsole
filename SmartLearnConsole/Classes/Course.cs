using SmartLearnConsole.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnConsole.Classes
{
    public abstract class  Course : IReportable, IDiscountable
    {

        public string CourseCode { get; set; }
        public string Title { get; set; }
        public decimal BasePrice { get; set; }
        public Instructor AssignedInstructor { get; set; }

        protected Course(string courseCode, string title, decimal basePrice, Instructor assignedInstructor)
        {
            CourseCode = courseCode;
            Title = title;
            BasePrice = basePrice;
            AssignedInstructor = assignedInstructor;
        }
        public virtual decimal CalculateFinalPrice()
        {
            return BasePrice;
        }
        public virtual decimal ApplyDiscount(decimal percentage)
        {
            if(percentage < 0 || percentage > 100)
            {
                Console.WriteLine($"Invalid discount percentage: {percentage}. It must be between 0 and 100.");
                return CalculateFinalPrice();
            }
            return CalculateFinalPrice() * (1 - percentage / 100);
        }

        public virtual string GenerateSummaryReport()   
        {
            StringBuilder report = new StringBuilder();
            report.AppendLine($"Course Summary Report for {Title} ({CourseCode}):");
            report.AppendLine($"Instructor: {AssignedInstructor?.FullName ?? "Unassigned"}");
            report.AppendLine($"Base Price: {BasePrice:F2}");
            report.AppendLine($"Final Price: {CalculateFinalPrice():F2}");
            return report.ToString();
        }
    }
}
