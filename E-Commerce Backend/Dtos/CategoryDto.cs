using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Backend.Dtos
{
    public class CategoryDto
    {
        [Required]

        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public int CollegeId { get; set; }
    }
}
