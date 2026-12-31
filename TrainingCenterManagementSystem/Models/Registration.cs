using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    internal class Registration
    {
        public DateTime RegistrationDate { get; set; }

        public double? Result { get; set; }
        public int TraineeId { get; set; }
        public Trainee Trainee { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public List<Payment> Payments { get; set; } = new List<Payment>();
    }
}
