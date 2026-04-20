using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TutorConnect.API.Models
{
    public class Student_Module
    {
        [Key]
        public int Enrollment_ID { get; set; }

        [ForeignKey("Student")]
        public int Student_ID { get; set; }
        public User? Student { get; set; }

        [ForeignKey("Module")]
        public string Module_Code { get; set; } = string.Empty;
        public Module? Module { get; set; }

        public DateTime Enrollment_Date { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public string? Unenroll_Reason { get; set; }
        public DateTime? Unenroll_Date { get; set; }
    }
}
