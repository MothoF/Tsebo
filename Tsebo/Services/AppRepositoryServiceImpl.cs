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
                throw new DuplicateResourceException($"Resource with username {userTask.Username} and concept code {userTask.ConceptCode} already exists!");
            }
            var createdTask = dbContext.UserTasks.Add(userTask.ToEntity());
            await dbContext.SaveChangesAsync();
            return createdTask.Entity.ToResponse();
        }

        async Task<bool> IApplicationRepositoryService.DeleteUserTaskAsync(string username, string conceptCode)
        {
            var task = await dbContext.UserTasks.FindAsync(username, conceptCode);

            if (task == null) {
                throw new ResourceNotFoundException($"Resource with username {username} and concept code {conceptCode} does not exist.");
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
            throw new ResourceNotFoundException($"Resource with username {username} does not exist.");
        }

        async Task<UserTaskResponse> IApplicationRepositoryService.GetUserTaskAsync(string username, string conceptCode)
        {
            var task = await dbContext.UserTasks.FindAsync(username, conceptCode);
            if (task == null) {
                throw new ResourceNotFoundException($"Resource with username {username} and concept code {conceptCode} does not exist.");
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
            throw new ResourceNotFoundException($"Resource with username {username} does not exist.");
        }

        async Task<bool> IApplicationRepositoryService.UpdateUserTaskAsync(string username, string conceptCode, UserTaskRequest userTask)
        {
            var existingTask = await dbContext.UserTasks.FindAsync(username, conceptCode);
            if (existingTask == null)
            {
                throw new ResourceNotFoundException($"Resource with username {username} and concept code {conceptCode} does not exist.");
            }

            dbContext.UserTasks.Entry(existingTask).CurrentValues.SetValues(userTask.ToEntity());
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
