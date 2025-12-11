namespace E_Commerce_Backend.Models
{
    public class UserOtp
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Otp { get; set; }
        public DateTime ExpireAt { get; set; }
        public bool IsUsed { get; set; } = false;
    }
}
