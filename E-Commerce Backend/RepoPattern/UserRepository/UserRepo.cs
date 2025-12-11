using E_Commerce_Backend.AppDbContext;
using E_Commerce_Backend.Dtos;
using E_Commerce_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Backend.Services.UserRepository
{
    public class UserRepo : IUserRepo
    {
        private readonly dbcontext _context;

        public UserRepo(dbcontext context)
        {
            _context = context;
        }

        public async Task<User> Register(RegisterDto dto)
        {
            var user = new User
            {
                UserName = dto.UserName,
                PhoneNumber = dto.PhoneNumber,
                UserEmailAddress = dto.UserEmailAddress,
                UserPassword = dto.UserPassword
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> Login(string email, string password)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.UserEmailAddress == email && x.UserPassword == password);
        }

        public async Task<User> GetByEmail(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.UserEmailAddress == email);
        }

        public async Task<User> GetByRefreshToken(string token)
        {
            return await _context.Users
                .Include(x => x.RefreshTokens)
                .FirstOrDefaultAsync(x => x.RefreshTokens.Any(t => t.Token == token));
        }

        public async Task AddRefreshToken(int userId, RefreshToken refreshToken)
        {
            var user = await _context.Users
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            user.RefreshTokens.Add(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRefreshToken(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Update(refreshToken);
            await _context.SaveChangesAsync();
        }
    }
}
