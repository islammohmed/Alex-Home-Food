using Alex_Home_Food.DTOs;

namespace Alex_Home_Food.Business.Interfaces
{
    public interface IAuthService
    {
        Task<UserDto?> AuthenticateAsync(string username, string password);
        Task RegisterAsync(UserDto user);
    }
}