using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class Booking
    {
        [Key]
        public int Booking_ID { get; set; }

        // Links the Student making the booking
        public int Student_ID { get; set; }
        public User? Student { get; set; }

        // Links to the available time slot
        public int Booking_Slot_ID { get; set; }
        public Booking_Slot? Booking_Slot { get; set; }
    }
}