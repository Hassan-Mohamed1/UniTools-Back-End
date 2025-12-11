using E_Commerce_Backend.Dtos;
using E_Commerce_Backend.Models;

public interface IUserRepo
{
    Task<User> Register(RegisterDto dto);
    Task<User> Login(string email, string password);

    Task<User> GetByEmail(string email);

    Task<User> GetByRefreshToken(string token);
    Task AddRefreshToken(int userId, RefreshToken refreshToken);
    Task UpdateRefreshToken(RefreshToken refreshToken);
}
