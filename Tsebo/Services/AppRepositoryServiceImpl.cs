using Microsoft.EntityFrameworkCore;
using Tsebo.Entities;
using Tsebo.Repository;
using Tsebo.DTOs;
using Tsebo.Exceptions;

namespace Tsebo.Services
{
    public class AppRepositoryServiceImpl : IApplicationRepositoryService
    {
        private readonly ApplicationDbContext dbContext;

        public AppRepositoryServiceImpl(ApplicationDbContext dbContext) {
            this.dbContext = dbContext;
        }
        async Task<UserTaskResponse> IApplicationRepositoryService.SaveUserTaskAsync(UserTaskRequest userTask)
        {
            if (await dbContext.UserTasks.AnyAsync(ut => ut.Username == userTask.Username && ut.ConceptCode == userTask.ConceptCode)){
                return null;
            }
            var createdTask = dbContext.UserTasks.Add(userTask.ToEntity());
            await dbContext.SaveChangesAsync();
            return createdTask.Entity.ToResponse();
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

        async Task<bool> IApplicationRepositoryService.DeleteAllUserTasksAsync(string username)
        {
            if (await dbContext.Users.AnyAsync(u => u.Username == username)){
                await dbContext.UserTasks.Where(ut => ut.Username == username).ExecuteDeleteAsync();
                dbContext.ChangeTracker.Clear();
                return true;
            }
            return false;
        }

        async Task<UserTaskResponse?> IApplicationRepositoryService.GetUserTaskAsync(string username, string conceptCode)
        {
            var task = await dbContext.UserTasks.FindAsync(username, conceptCode);
            if (task == null) {
                return null;
            }
            return task.ToResponse();
        }

        async Task<List<UserTaskResponse>> IApplicationRepositoryService.GetAllUserTasksAsync(string username)
        {
            if (await dbContext.Users.AnyAsync(u => u.Username == username))
            {
                var allUserTasks = await dbContext.UserTasks.Where(ut => ut.Username == username!).Select(ut => ut.ToResponse()).ToListAsync();
                return allUserTasks;
            }
            throw new ResourceNotFoundException($"username {username} does not exist.");
        }

        async Task<bool> IApplicationRepositoryService.UpdateUserTaskAsync(string username, string conceptCode, UserTaskRequest userTask)
        {
            var existingTask = await dbContext.UserTasks.FindAsync(username, conceptCode);
            if (existingTask == null)
            {
                return false;
            }

            dbContext.UserTasks.Entry(existingTask).CurrentValues.SetValues(userTask.ToEntity());
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
