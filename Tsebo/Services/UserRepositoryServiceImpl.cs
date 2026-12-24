using Microsoft.AspNetCore.Identity;
using Tsebo.Entities;

namespace Tsebo.Services
{
    public class UserRepositoryServiceImpl : IUserRepositoryService
    {
        public Task<Users> GetUserByIdAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public Task<IdentityResult> AddUserAsync(Users user, string password)
        {
            throw new NotImplementedException();
        }

        public Task UpdateUserAsync(int userId, Users updatedUser)
        {
            throw new NotImplementedException();
        }

        public Task DeleteUserAsync(int userId)
        {
            throw new NotImplementedException();
        }
    }
}