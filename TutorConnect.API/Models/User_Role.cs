using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class User_Role
    {
        [Key]
        public int User_Role_ID { get; set; }
        public string User_Role_Name { get; set; } = string.Empty;

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}