namespace Tsebo.Tests;

using Tsebo.Services;
using Tsebo.Entities;
using Microsoft.EntityFrameworkCore;
using Tsebo.Repository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Tsebo.DTOs;
using Tsebo.Exceptions;

[Collection("ApplicationFactoryCollection")]
public class AppRepoTests : IClassFixture<AppDataFixture>, IAsyncLifetime
{
    private readonly IApplicationRepositoryService repositoryService;
    private readonly CustomWebApplicationFactory factory;
    private readonly ApplicationDbContext dbContext;
    private readonly IServiceScope scope;

    public AppRepoTests(CustomWebApplicationFactory factory)
    {
        this.factory = factory;
        this.scope = this.factory.Services.CreateScope();
        this.repositoryService = this.scope.ServiceProvider.GetRequiredService<IApplicationRepositoryService>();
        this.dbContext = this.scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    }

    [Fact]
    public async Task AddUserTask_ValidUserTask_Succeed()
    {
        UserTaskRequest task = new UserTaskRequest(1, "ARS", new DateOnly(2026, 12, 15), "InProgress","Medium");

        UserTaskResponse createdTask = await repositoryService.SaveUserTaskAsync(task);
        UserTaskResponse savedTask = await repositoryService.GetUserTaskAsync(task.UserId, task.ConceptCode);

        Assert.NotNull(savedTask);
        Assert.Equal(createdTask.UserName, savedTask.UserName);
        Assert.Equal(createdTask.ConceptName, savedTask.ConceptName);
        Assert.Equal(createdTask.Deadline, savedTask.Deadline);
        Assert.Equal(createdTask.Status, savedTask.Status);
        Assert.Equal(createdTask.Priority, savedTask.Priority);

        await repositoryService.DeleteUserTaskAsync(task.UserId, task.ConceptCode);
    }

    [Fact]
    public async Task UpdateUserTask_ValidUpdate_Succeed()
    {
        UserTaskRequest task = new UserTaskRequest(2, "HashM", new DateOnly(2026, 11, 30), "InProgress", "High");
        UserTaskResponse createdTask = await repositoryService.SaveUserTaskAsync(task);
        UserTaskResponse savedTask = await repositoryService.GetUserTaskAsync(task.UserId, task.ConceptCode);

        Assert.NotNull(savedTask);

        UserTaskRequest taskUpdate = new UserTaskRequest(2, "HashM", new DateOnly(2026, 11, 30), "Complete", "High");

        bool didUpdateSucceed = await repositoryService.UpdateUserTaskAsync(2,"HashM",taskUpdate);
        UserTaskResponse updatedTask = await repositoryService.GetUserTaskAsync(2, "HashM");

        Assert.True(didUpdateSucceed);

        Assert.Equal(savedTask.UserName, updatedTask.UserName);
        Assert.Equal(savedTask.ConceptName, updatedTask.ConceptName);
        Assert.Equal(taskUpdate.Status, updatedTask.Status);

        await repositoryService.DeleteUserTaskAsync(task.UserId, taskUpdate.ConceptCode);
    }

    [Fact]
    public async Task UpdateUserTask_InvalidUpdate_Fail() { 
        UserTaskRequest taskUpdate = new UserTaskRequest(1, "DoubLnkdLst", new DateOnly(2026, 12, 16), "InProgress", "Low");
        Exception exception = await Assert.ThrowsAsync<ResourceNotFoundException>(async () => await repositoryService.UpdateUserTaskAsync(1, "DoubLnkdLst", taskUpdate));
        Assert.Equal($"Resource with user id {taskUpdate.UserId} and concept code {taskUpdate.ConceptCode} does not exist.", exception.Message);
    }

    [Fact]
    public async Task GetUserTask_ValidCredentials_Succeed() {
        int userId = 1;
        string conceptCode = "HashM";
        UserTaskResponse taskCreated = await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest(userId, conceptCode, new DateOnly(2026, 12, 31), null, "Low")
        );

        UserTaskResponse savedTask = await repositoryService.GetUserTaskAsync(userId, conceptCode);
        
        Assert.NotNull(savedTask);
        Assert.Equal(taskCreated.UserName, savedTask.UserName);
        Assert.Equal(taskCreated.ConceptName, savedTask.ConceptName);

        await repositoryService.DeleteUserTaskAsync(userId, conceptCode);
    }

    [Fact]
    public async Task GetUserTask_InvalidCredentials_Fail() {
        int userId = 3;
        string conceptCode = "HashS";

        Exception exception = await Assert.ThrowsAsync<ResourceNotFoundException>(async () => await repositoryService.GetUserTaskAsync(userId, conceptCode));
        Assert.Equal($"Resource with user id {userId} and concept code {conceptCode} does not exist.", exception.Message);
    }

    [Fact]
    public async Task GetUserTasks_AllUserTasks_Succeed() {
        int userIdJane = 2;
        int userIdJohn = 1;
        await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest(userIdJane, "HashM", new DateOnly(2026, 11, 30), "InProgress", "High")
        );
        await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest(userIdJane, "ARS", new DateOnly(2026, 12, 2), "InProgress", "Medium")
        );

        List<UserTaskResponse> allUserTasksJane = await repositoryService.GetAllUserTasksAsync(userIdJane);
        List<UserTaskResponse> allUserTasksJohn = await repositoryService.GetAllUserTasksAsync(userIdJohn);

        Assert.NotEmpty(allUserTasksJane);
        Assert.Equal(2, allUserTasksJane.Count);
        Assert.Empty(allUserTasksJohn);

        await repositoryService.DeleteUserTaskAsync(userIdJane, "HashM");
        await repositoryService.DeleteUserTaskAsync(userIdJane, "ARS");
    }

    [Fact]
    public async Task DeleteUserTask_ValidTask_Succeed() {
        int userId = 1;
        string conceptCode = "HashM";
        await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest(userId, conceptCode, new DateOnly(2026, 11, 30), "InProgress", "High")
        );

        bool didDeleteSucceed = await repositoryService.DeleteUserTaskAsync(userId, conceptCode);

        Assert.True(didDeleteSucceed);
        Exception exception = await Assert.ThrowsAsync<ResourceNotFoundException>(async () => { await repositoryService.GetUserTaskAsync(userId, conceptCode); });
        Assert.Equal($"Resource with user id {userId} and concept code {conceptCode} does not exist.", exception.Message);
    }

    [Fact]
    public async Task DeleterUserTask_InvalidTask_Fail() {
        int userId = 2;
        string conceptCode = "CircLnkdLst";

        Exception exception = await Assert.ThrowsAsync<ResourceNotFoundException>(async () => await repositoryService.DeleteUserTaskAsync(userId, conceptCode));
        Assert.Equal($"Resource with user id {userId} and concept code {conceptCode} does not exist.", exception.Message);
    }

    [Fact]
    public async Task DeleteUserTasks_RemoveAll_Succeed() {
        int userId = 1;
        await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest(userId, "HashM", new DateOnly(2026, 11, 30), "InProgress", "High")
        );
        await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest(userId, "ARS", new DateOnly(2026, 12, 2), "InProgress", "Medium")
        );

        await repositoryService.DeleteAllUserTasksAsync(userId);
        List<UserTaskResponse> remainingTasks = await repositoryService.GetAllUserTasksAsync(userId);

        Assert.Empty(remainingTasks);
    }
    public async Task DisposeAsync()
    {
        await dbContext.Concepts
        .Where(c => c.ConceptCode == "ARS"
                 || c.ConceptCode == "HashM")
        .ExecuteDeleteAsync();

        await dbContext.Topics
            .Where(t => t.TopicCode == "06")
            .ExecuteDeleteAsync();

        // await dbContext.Users
        //     .Where(u => u.UserName == "johndoe@testing.com"
        //              || u.UserName == "janedoe@testing.com")
        //     .ExecuteDeleteAsync();
        await dbContext.SaveChangesAsync();
        scope.Dispose();
    }

    public async Task InitializeAsync()
    {
        // Users user1 = new Users("johndoe@testing.com", "John", "Doe", null);
        // Users user2 = new Users("janedoe@testing.com", "Jane", "Doe", null);

        Topics topic = new Topics("06", "Collections", null, null);
        
        Concepts concept1 = new Concepts("ARS", "Arrays", "06", null, null);
        Concepts concept2 = new Concepts("HashM", "HashMaps", "06", null, null);

        // dbContext.Users.Add(user1);
        // dbContext.Users.Add(user2);
        dbContext.Topics.Add(topic);
        dbContext.Concepts.Add(concept1);
        dbContext.Concepts.Add(concept2);
        await dbContext.SaveChangesAsync();
    }
}
