using Tsebo.Entities;

namespace Tsebo.Services
{
    public interface IUserRepositoryService
    {
        Task<Users> GetUserByIdAsync(int userId);
        Task AddUserAsync(Users user);
        Task UpdateUserAsync(Users user);
        Task DeleteUserAsync(int userId);
    }
}