using Microsoft.EntityFrameworkCore;
using Tsebo.Entities;
using Tsebo.Repository;

namespace Tsebo.Services
{
    public class AppRepositoryServiceImpl : IApplicationRepositoryService
    {
        private readonly ApplicationDbContext dbContext;

        public AppRepositoryServiceImpl(ApplicationDbContext dbContext) {
            this.dbContext = dbContext;
        }
        async Task<UserTasks> IApplicationRepositoryService.SaveUserTaskAsync(UserTasks userTask)
        {
            var createdTask = dbContext.UserTasks.Add(userTask);
            await dbContext.SaveChangesAsync();
            return createdTask.Entity;
        }

        Task<bool> IApplicationRepositoryService.DeleteUserTaskAsync(string username, string conceptCode)
        {
            throw new NotImplementedException();
        }

        Task<bool> IApplicationRepositoryService.DeleteAllUserTasksAsync(string username)
        {
            throw new NotImplementedException();
        }

        async Task<UserTasks> IApplicationRepositoryService.GetUserTaskAsync(string username, string conceptCode)
        {
            var task = await dbContext.UserTasks.FindAsync(username, conceptCode);
            return task;
        }

        Task<List<UserTasks>> IApplicationRepositoryService.GetAllUserTasksAsync(string username)
        {
            throw new NotImplementedException();
        }

        async Task<bool> IApplicationRepositoryService.UpdateUserTaskAsync(string username, string conceptCode, UserTasks userTask)
        {
            var existingTask = await dbContext.UserTasks.FindAsync(username, conceptCode);
            if (existingTask == null)
            {
                return false;
            }

            dbContext.UserTasks.Entry(existingTask).CurrentValues.SetValues(userTask);
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
