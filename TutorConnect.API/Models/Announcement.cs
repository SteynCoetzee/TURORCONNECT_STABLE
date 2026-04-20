using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class Announcement
    {
        [Key]
        public int Announcement_ID { get; set; }
        public string Announcement_Name { get; set; } = string.Empty;
        public string Announcement_Details { get; set; } = string.Empty;
        public string Announcement_Type { get; set; } = "Update"; // Update, Deadline, Event, Resource
        public DateTime Date_Posted { get; set; } = DateTime.UtcNow;

        // Either a Tutor or an Admin can make an announcement
        public int? Tutor_ID { get; set; }
        public int? Admin_ID { get; set; }

        public string Module_Code { get; set; } = string.Empty;
    }
}