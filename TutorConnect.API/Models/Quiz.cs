using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class Quiz
    {
        [Key]
        public int Quiz_ID { get; set; }
        public string Quiz_Name { get; set; } = string.Empty;
        public string Quiz_Details { get; set; } = string.Empty;
        public DateTime Quiz_Date { get; set; }
        public TimeSpan Start_Time { get; set; }
        public TimeSpan End_Time { get; set; }

        // Links to the Module
        public string Module_Code { get; set; } = string.Empty;
        public Module? Module { get; set; }
    }
}