using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnConsole.Classes
{
    public class LiveCourse : Course
    {
        public int MaxSeats { get; set; }
        public int LiveHours { get; set; }
        public LiveCourse(string courseCode, string title, decimal basePrice, Instructor assignedInstructor) : base(courseCode, title, basePrice, assignedInstructor)
        {
        }

        public override decimal CalculateFinalPrice()
        {
            return BasePrice * 1.10m;
            
        }
    }
}
