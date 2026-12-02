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

        async Task<bool> IApplicationRepositoryService.DeleteUserTaskAsync(string username, string conceptCode)
        {
            var task = await dbContext.UserTasks.FindAsync(username, conceptCode);

            if (task == null) { 
                return false;
            }

            dbContext.UserTasks.Remove(task);
            await dbContext.SaveChangesAsync();
            return true;
        }

        async Task IApplicationRepositoryService.DeleteAllUserTasksAsync(string username)
        {
            await dbContext.UserTasks.Where(ut => ut.Username == username).ExecuteDeleteAsync();
            dbContext.ChangeTracker.Clear();
        }

        async Task<UserTasks> IApplicationRepositoryService.GetUserTaskAsync(string username, string conceptCode)
        {
            var task = await dbContext.UserTasks.FindAsync(username, conceptCode);
            return task;
        }

        async Task<List<UserTasks>> IApplicationRepositoryService.GetAllUserTasksAsync(string username)
        {
            var allUserTasks = await dbContext.UserTasks.Where(ut => ut.Username == username!).ToListAsync<UserTasks>();
            return allUserTasks;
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
