using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    internal class Trainer : User
    {
        public decimal Salary { get; set; }

        public List<Course> Courses { get; set; } = new List<Course>();
    }
}
