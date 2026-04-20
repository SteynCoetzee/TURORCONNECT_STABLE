using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TutorConnect.API.Models
{
    public class Tutor_Module
    {
        [Key]
        public int Tutor_Module_ID { get; set; }

        [ForeignKey("Tutor")]
        public int Tutor_ID { get; set; }
        public User? Tutor { get; set; }

        [ForeignKey("Module")]
        public string Module_Code { get; set; } = string.Empty;
        public Module? Module { get; set; }

        public DateTime Assigned_Date { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
