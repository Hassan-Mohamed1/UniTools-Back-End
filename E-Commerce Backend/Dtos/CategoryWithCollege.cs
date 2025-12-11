using E_Commerce_Backend.Models;
using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Backend.Dtos
{
    public class CategoryWithCollege
    {
        [Required]
        public string NameEn { get; set; }
        public string NameAr { get; set; }

        // FK → College
        public CollegeDto College { get; set; }
    }
}
