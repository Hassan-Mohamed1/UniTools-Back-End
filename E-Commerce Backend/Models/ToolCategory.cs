using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Backend.Models
{
    public class ToolCategory
    {
        public int ToolCategoryId { get; set; }
        [Required]

        public string NameEn { get; set; }
        public string NameAr { get; set; }

        // FK → College
        public int CollegeId { get; set; }
        public College College { get; set; }

        public ICollection<Tools> Tools { get; set; }
    }
}
