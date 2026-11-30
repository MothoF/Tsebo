using Tsebo.Entities;

namespace Tsebo.Services
{
    public interface IApplicationRepositoryService
    {
        public Task<UserTasks> GetUserTaskAsync(string username, string conceptCode);

        public Task<List<UserTasks>> GetAllUserTasksAsync(string username);

        public Task<bool> UpdateUserTaskAsync(string username, string conceptCode, UserTasks userTask);

        public Task<UserTasks> SaveUserTaskAsync(UserTasks userTask);

        public Task<bool> DeleteAllUserTasksAsync(string username);

        public Task<bool> DeleteUserTaskAsync(string username, string conceptCode);
    }
}
