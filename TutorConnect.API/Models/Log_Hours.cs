using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class Log_Hours
    {
        [Key]
        public int Log_Hours_ID { get; set; }

        public DateOnly Log_Hours_Date { get; set; }
        public TimeOnly Log_Hours_Time { get; set; }

        public decimal Log_Hours_Amount { get; set; } 

        public int Tutor_ID { get; set; }
        public User? Tutor { get; set; }
        public bool IsApproved { get; set; } = false;
        public DateTime? ApprovalDate { get; set; }

        public int? ApprovedBy_Admin_ID { get; set; }
    }
}