using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class User
    {
        [Key]
        public int User_ID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public int User_Role_ID { get; set; }
        public User_Role? User_Role { get; set; }
        public string? PasswordResetCode { get; set; }
        public DateTime? PasswordResetCodeExpiration { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Bio { get; set; }
    }
}