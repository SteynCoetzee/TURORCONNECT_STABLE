using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class Payment
    {
        [Key]
        public int Payment_ID { get; set; }
        public decimal Amount { get; set; }
        public DateTime Payment_Date { get; set; }
        public string Payment_Status { get; set; } = "Pending"; // "Paid", "Pending", "Failed"

        // Iteration 2 EFT/Ozow Fields
        public string? Account_Name { get; set; }
        public string? Account_Number { get; set; }
        public string? Branch_Code { get; set; }
        public string? Bank { get; set; }
        public string? Payment_Reference { get; set; }

        // Foreign Keys
        public int Student_ID { get; set; }
        public User? Student { get; set; }

        public string Module_Code { get; set; } = string.Empty;
        public Module? Module { get; set; }
    }
}