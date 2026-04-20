using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class Module
    {
        [Key]
        public string Module_Code { get; set; } = string.Empty; // e.g., "INF370"
        public string Module_Name { get; set; } = string.Empty;
        public string Module_Description { get; set; } = string.Empty;
        public decimal Module_Price { get; set; }
    }
}