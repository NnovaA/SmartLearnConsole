using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnConsole.Classes
{
    public class RecordedCourse : Course
    {
        public int TotalVideosCount { get; set; }
        public bool HasLifetimeAccess { get; }
        public RecordedCourse(string courseCode, string title, decimal basePrice, Instructor assignedInstructor) : base(courseCode, title, basePrice, assignedInstructor)
        {
        }

        public override decimal CalculateFinalPrice()
        {
            return HasLifetimeAccess? BasePrice + 20m : BasePrice;
        }
    }
}
