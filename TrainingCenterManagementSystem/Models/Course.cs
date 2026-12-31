using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    internal class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public decimal Fee { get; set; }

        public int TrainerId { get; set; }

        public Trainer Trainer { get; set; }
        
        public List<TrainingGroup> TrainingGroups { get; set; } = new List<TrainingGroup>();

        public List<Registration> Registrations { get; set; } = new List<Registration>();
  
    }
}
