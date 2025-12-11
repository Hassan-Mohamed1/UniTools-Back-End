using System.ComponentModel.DataAnnotations;

namespace E_Commerce_Backend.Dtos
{
    public class returnDataUser
    {
        public int UserId { get; set; }

        [Required]
        public string UserName { get; set; }
        [Required]
        public string PhoneNumber { get; set; }

        [EmailAddress]
        public string UserEmailAddress { get; set; }
    }
}
