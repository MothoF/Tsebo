using Tsebo.Entities;
using Tsebo.DTOs;

namespace Tsebo.Services
{
    public interface IApplicationRepositoryService
    {
        public Task<UserTaskResponse> GetUserTaskAsync(int userId, string conceptCode);

        public Task<List<UserTaskResponse>> GetAllUserTasksAsync(int userId);

        public Task<bool> UpdateUserTaskAsync(int userId, string conceptCode, UserTaskRequest userTask);

        public Task<UserTaskResponse> SaveUserTaskAsync(UserTaskRequest userTask);

        public Task<bool> DeleteAllUserTasksAsync(int userId);

        public Task<bool> DeleteUserTaskAsync(int userId, string conceptCode);
    }
}
