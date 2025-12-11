using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Backend.Dtos
{
    public class ToolsDto
    {
        [Required]
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public string? ImageUrl { get; set; }

        // FK → Category
        public int CategoryId { get; set; }
    }
}
