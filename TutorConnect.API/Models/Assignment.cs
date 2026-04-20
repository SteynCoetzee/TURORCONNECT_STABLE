using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class Assignment
    {
        [Key]
        public int Assignment_ID { get; set; }
        public string Assignment_Name { get; set; } = string.Empty;
        public DateTime Assignment_Date { get; set; }

        // Links to the Module
        public string Module_Code { get; set; } = string.Empty;
        public Module? Module { get; set; }
    }
}