using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class Audit_Log
    {
        [Key]
        public int Audit_Log_ID { get; set; }
        public DateOnly Audit_Date { get; set; }
        public TimeOnly Audit_Time { get; set; }
        public int User_ID { get; set; }
        public string Transaction_Type { get; set; } = string.Empty; // e.g., "Deleted Module", "Booked Session"
        public string Critical_Data { get; set; } = string.Empty; // e.g., "Module_Code: INF370"
    }
}