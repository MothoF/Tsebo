using Microsoft.AspNetCore.Identity;
using Tsebo.Entities;

namespace Tsebo.Services
{
    public interface IUserRepositoryService
    {
        Task<Users> GetUserByIdAsync(int userId);
        Task<IdentityResult> AddUserAsync(Users user, string password);
        Task UpdateUserAsync(int userId, Users updatedUser);
        Task DeleteUserAsync(int userId);
    }
}