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
            if (await dbContext.UserTasks.AnyAsync(ut => ut.UserId == userTask.UserId && ut.ConceptCode == userTask.ConceptCode)){
                throw new DuplicateResourceException($"Resource with user id {userTask.UserId} and concept code {userTask.ConceptCode} already exists.");
            }
            dbContext.UserTasks.Add(userTask.ToEntity());
            await dbContext.SaveChangesAsync();
            var savedTask = await dbContext.UserTasks.Include(ut => ut.User).Include(ut => ut.Concept).ThenInclude(c => c.Topic)
            .SingleAsync(ut => ut.UserId == userTask.UserId && ut.ConceptCode == userTask.ConceptCode);
            return savedTask.ToResponse();
        }

        async Task<bool> IApplicationRepositoryService.DeleteUserTaskAsync(int userId, string conceptCode)
        {
            var task = await dbContext.UserTasks.FindAsync(userId, conceptCode);

            if (task == null) {
                throw new ResourceNotFoundException($"Resource with user id {userId} and concept code {conceptCode} does not exist.");
            }

            dbContext.UserTasks.Remove(task);
            await dbContext.SaveChangesAsync();
            return true;
        }

        async Task<bool> IApplicationRepositoryService.DeleteAllUserTasksAsync(int userId)
        {
            if (await dbContext.Users.AnyAsync(u => u.Id == userId)){
                await dbContext.UserTasks.Where(ut => ut.UserId == userId).ExecuteDeleteAsync();
                dbContext.ChangeTracker.Clear();
                return true;
            }
            throw new ResourceNotFoundException($"Resource with user id {userId} does not exist.");
        }

        async Task<UserTaskResponse> IApplicationRepositoryService.GetUserTaskAsync(int userId, string conceptCode)
        {
            var task = await dbContext.UserTasks.Include(ut => ut.User).Include(ut => ut.Concept).ThenInclude(c => c.Topic)
            .SingleOrDefaultAsync(ut => ut.UserId == userId && ut.ConceptCode == conceptCode);
            if (task == null) {
                throw new ResourceNotFoundException($"Resource with user id {userId} and concept code {conceptCode} does not exist.");
            }
            return task.ToResponse();
        }

        async Task<List<UserTaskResponse>> IApplicationRepositoryService.GetAllUserTasksAsync(int userId)
        {
            if (await dbContext.Users.AnyAsync(u => u.Id == userId))
            {
                var allUserTasks = await dbContext.UserTasks.Where(ut => ut.UserId == userId).Select(ut => ut.ToResponse()).ToListAsync();
                return allUserTasks;
            }
            throw new ResourceNotFoundException($"Resource with user id {userId} does not exist.");
        }

        async Task<bool> IApplicationRepositoryService.UpdateUserTaskAsync(int userId, string conceptCode, UserTaskRequest userTask)
        {
            var existingTask = await dbContext.UserTasks.FindAsync(userId, conceptCode);
            if (existingTask == null)
            {
                throw new ResourceNotFoundException($"Resource with user id {userId} and concept code {conceptCode} does not exist.");
            }

            dbContext.UserTasks.Entry(existingTask).CurrentValues.SetValues(userTask.ToEntity());
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
