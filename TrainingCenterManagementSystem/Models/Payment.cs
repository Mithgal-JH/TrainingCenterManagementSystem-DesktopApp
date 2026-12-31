using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingCenterManagementSystem.Models
{
    internal class Payment
    {
        
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }

        public int TraineeId { get; set; }
        public int CourseId { get; set; }

        public Registration Registration { get; set; }

    }
}
