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
        async Task<UserTasks> IApplicationRepositoryService.CreateUserTasksAsync(UserTasks userTask)
        {
            var createdTask = dbContext.UserTasks.Add(userTask);
            await dbContext.SaveChangesAsync();
            return createdTask.Entity;
        }

        Task<bool> IApplicationRepositoryService.DeleteUserTasksById(string username, string conceptCode)
        {
            throw new NotImplementedException();
        }

        Task<bool> IApplicationRepositoryService.DeleteUserTasksByUsernameAsync(string username)
        {
            throw new NotImplementedException();
        }

        async Task<UserTasks> IApplicationRepositoryService.GetUserTaskByIdAsync(string username, string conceptCode)
        {
            var task = await dbContext.UserTasks.FindAsync(username, conceptCode);
            return task;
        }

        Task<List<UserTasks>> IApplicationRepositoryService.GetUserTasksByUsernameAsync(string username)
        {
            throw new NotImplementedException();
        }

        async Task<bool> IApplicationRepositoryService.UpdateUserTasksAsync(string username, string conceptCode, UserTasks userTask)
        {
            var existsingTask = await dbContext.UserTasks.FindAsync(username, conceptCode);
            if (existsingTask == null)
            {
                return false;
            }

            dbContext.UserTasks.Entry(existsingTask).CurrentValues.SetValues(userTask);
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
