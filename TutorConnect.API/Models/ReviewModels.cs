using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class Tutor_Review
    {
        [Key]
        public int Tutor_Review_ID { get; set; }
        public int Tutor_Rating { get; set; } // e.g., 1 to 5
        public int Student_ID { get; set; }
        public int Tutor_ID { get; set; }
    }

    public class Session_Review
    {
        [Key]
        public int Session_Review_ID { get; set; }
        public int Session_Rating { get; set; }
        public string Session_Description { get; set; } = string.Empty;
        public int Student_ID { get; set; }
        public int Session_ID { get; set; }
    }

    public class Testimonial_Category
    {
        [Key]
        public int Testimonial_Category_ID { get; set; }
        public string Test_Category_Name { get; set; } = string.Empty;
    }

    public class Testimonial
    {
        [Key]
        public int Testimonial_ID { get; set; }
        public string Testimonial_Description { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = false; // Admins must approve these!

        public int Student_ID { get; set; }
        public int Testimonial_Category_ID { get; set; }
    }
}