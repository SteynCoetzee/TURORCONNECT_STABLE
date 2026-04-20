using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class Module_Resource
    {
        [Key]
        public int Module_Resource_ID { get; set; }
        public string Module_Resource_Name { get; set; } = string.Empty;
        public string Module_Resource_Type_ID { get; set; } = string.Empty;

        // Links to the Module
        public string Module_Code { get; set; } = string.Empty;
        public Module? Module { get; set; }
    }
}