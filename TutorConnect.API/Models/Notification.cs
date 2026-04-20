using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class Notification
    {
        [Key]
        public int Notification_ID { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime Date_Sent { get; set; } = DateTime.UtcNow;
        public bool Is_Read { get; set; } = false;

        // Links to the user receiving the notification
        public int User_ID { get; set; }
        public User? User { get; set; }
    }
}