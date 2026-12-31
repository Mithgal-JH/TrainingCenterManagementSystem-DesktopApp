using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    internal class Trainee : User
    {
        public string Phone { get; set; }
        public List<TrainingGroup> TrainingGroups { get; set; } = new List<TrainingGroup>();
        public List<Registration> Registrations { get; set; } = new List<Registration>();
    }
}
