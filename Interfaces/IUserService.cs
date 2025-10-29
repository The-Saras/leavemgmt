using Server.Models;

namespace Server.Interfaces
{
    public interface IUserService
    {
        Task<User> CreateUserAsync(User newUser);
        Task<User?> RegisteruserAsync(User newUser);
        Task<List<User>> GetUsersAsync();
        Task<string> LoginUserAsync(string username, string password);
    }
}