using E_Commerce_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Backend.AppDbContext
{
    public class dbcontext : DbContext
    {
        public dbcontext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<UserOtp> UserOtps { get; set; }
        public DbSet<Tools> Tools { get; set; }
        public DbSet<ToolCategory> categories { get; set; }
        public DbSet<College> colleges { get; set; }

    }
}
