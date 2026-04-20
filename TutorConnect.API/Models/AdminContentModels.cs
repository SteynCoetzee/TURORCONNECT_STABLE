using System.ComponentModel.DataAnnotations;

namespace TutorConnect.API.Models
{
    public class FAQ_Category
    {
        [Key]
        public int FAQ_Category_ID { get; set; }
        public string Category_Name { get; set; } = string.Empty;
    }

    public class FAQ
    {
        [Key]
        public int FAQ_ID { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public int FAQ_Category_ID { get; set; }
    }

    public class Media_Content
    {
        [Key]
        public int Media_ID { get; set; }
        public string Media_Name { get; set; } = string.Empty;
        public string Media_Address { get; set; } = string.Empty; // The URL/Path
    }

    public class Help_Page
    {
        [Key]
        public int Help_Page_ID { get; set; }
        public string Help_Page_Title { get; set; } = string.Empty;
        public string Help_Page_Description { get; set; } = string.Empty;
    }

    public class Help_Resource
    {
        [Key]
        public int Help_Video_ID { get; set; }
        public string Video_URL { get; set; } = string.Empty;
    }
}