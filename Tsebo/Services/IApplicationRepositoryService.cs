using Tsebo.Entities;
using Tsebo.DTOs;

namespace Tsebo.Services
{
    public interface IApplicationRepositoryService
    {
        public Task<UserTaskResponse> GetUserTaskAsync(string username, string conceptCode);

        public Task<List<UserTaskResponse>> GetAllUserTasksAsync(string username);

        public Task<bool> UpdateUserTaskAsync(string username, string conceptCode, UserTaskRequest userTask);

        public Task<UserTaskResponse> SaveUserTaskAsync(UserTaskRequest userTask);

        public Task<bool> DeleteAllUserTasksAsync(string username);

        public Task<bool> DeleteUserTaskAsync(string username, string conceptCode);
    }
}
