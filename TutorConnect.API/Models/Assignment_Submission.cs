using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TutorConnect.API.Models
{
    public class Assignment_Submission
    {
        [Key]
        public int Submission_ID { get; set; }

        // Assignment reference
        [ForeignKey("Assignment")]
        public int Assignment_ID { get; set; }
        public Assignment? Assignment { get; set; }

        // Student reference
        [ForeignKey("Student")]
        public int Student_ID { get; set; }
        public User? Student { get; set; }

        // Submission details
        public DateTime Submission_Date { get; set; } = DateTime.UtcNow;

        // File upload fields
        public string File_Name { get; set; } = string.Empty;
        public string File_Path { get; set; } = string.Empty;
        public string File_Type { get; set; } = string.Empty; // e.g., pdf, docx, txt
        public long File_Size { get; set; } // in bytes

        // Grading fields
        public decimal? Grade { get; set; }
        public string? Feedback { get; set; }
        public DateTime? Feedback_Date { get; set; }
        public int? Graded_By { get; set; } // Tutor ID who graded

        // For backward compatibility
        [NotMapped]
        public decimal Assignment_grade_amount 
        { 
            get => Grade ?? 0;
            set => Grade = value;
        }

        [NotMapped]
        public string Assignment_Feedback 
        { 
            get => Feedback ?? string.Empty;
            set => Feedback = value;
        }
    }
}