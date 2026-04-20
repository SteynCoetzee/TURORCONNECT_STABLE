using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    // 1. Quizzes
    public class Student_Quiz
    {
        [Key]
        public int Student_Quiz_ID { get; set; }
        public decimal Quiz_Score { get; set; }
        public int Student_ID { get; set; }
        public int Quiz_ID { get; set; }
        public Quiz? Quiz { get; set; }
        public DateTime Submission_Date { get; set; } = DateTime.UtcNow;
    }

    // 2. Recorded Sessions
    public class Recorded_Session
    {
        [Key]
        public int Recording_ID { get; set; }
        public DateTime Recording_Date { get; set; }
        public string Recording_Name { get; set; } = string.Empty;
        public string Recording_Filesize { get; set; } = string.Empty;
        public string Recording_Filetype { get; set; } = string.Empty;
        public string Module_Code { get; set; } = string.Empty;
        public int Session_ID { get; set; }
    }

    // 3. Attendance
    public class Attendance_Status
    {
        [Key]
        public int Attendance_Status_ID { get; set; }
        public string Status_Name { get; set; } = string.Empty;
    }

    public class Session_Attendance
    {
        [Key]
        public int Session_Attendance_ID { get; set; }

        // --- THIS IS THE LINE THAT FIXES YOUR ERROR! ---
        public string Session_Attendance_Name { get; set; } = string.Empty;

        public int Session_ID { get; set; }
        public int Student_ID { get; set; }
        public int Attendance_Status_ID { get; set; }
        public Attendance_Status? Attendance_Status { get; set; }
    }

    // 4. Booking Slots
    public class Booking_Slot
    {
        [Key]
        public int Booking_Slot_ID { get; set; }
        public DateOnly Slot_Date { get; set; }
        public TimeOnly Slot_Time { get; set; }
        public string Session_Type { get; set; } = string.Empty;
        public bool Is_Booked { get; set; } = false;
        public int Tutor_ID { get; set; }
    }

    // 5 & 6. Student Groups (With the required Many-to-Many Bridging Table)
    public class Student_Group
    {
        [Key]
        public int Student_Group_ID { get; set; }
        public string Group_Name { get; set; } = string.Empty;
    }

    public class Student_Group_Allocation
    {
        [Key]
        public int Allocation_ID { get; set; }
        public int Student_ID { get; set; }
        public int Student_Group_ID { get; set; }
        public Student_Group? Student_Group { get; set; }
    }

    // 7. Resource Types (Lookup table)
    public class Resource_Type
    {
        [Key]
        public int Resource_Type_ID { get; set; }
        public string Type_Name { get; set; } = string.Empty;
    }

    // 8. Business Rules
    public class Business_Rule
    {
        [Key]
        public int Rule_ID { get; set; }
        public string Rule_Name { get; set; } = string.Empty;
        public decimal Rule_Value { get; set; }
    }
}