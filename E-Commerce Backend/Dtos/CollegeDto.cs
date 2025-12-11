using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Backend.Dtos
{
    public class CollegeDto
    {
        [Required]
        public string NameEn { get; set; }
        public string NameAr { get; set; }
    }
}
