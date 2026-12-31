using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    internal class TrainingGroup
    {
        public int GroupId { get; set; }
        public string Room { get; set; }
        public string Time { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }

        public List<Trainee> Trainees { get; set; } = new List<Trainee>();
    }
}
