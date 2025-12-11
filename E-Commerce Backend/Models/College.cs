using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Backend.Models
{
    public class College
    {
        public int CollegeId { get; set; }
        [Required]
        public string NameEn { get; set; }
        public string NameAr { get; set; }

        public ICollection<ToolCategory> Categories { get; set; }
    }
}
