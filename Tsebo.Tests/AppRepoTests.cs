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
public class AppRepoTests : IAsyncLifetime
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
        UserTaskRequest task = new UserTaskRequest("johndoe@testing.com", "ARS", new DateOnly(2026, 12, 15), "InProgress","Medium");

        UserTaskResponse createdTask = await repositoryService.SaveUserTaskAsync(task);
        UserTaskResponse savedTask = await repositoryService.GetUserTaskAsync(task.Username, task.ConceptCode);

        Assert.NotNull(savedTask);
        Assert.Equal(createdTask.Username, savedTask.Username);
        Assert.Equal(createdTask.ConceptName, savedTask.ConceptName);
        Assert.Equal(createdTask.Deadline, savedTask.Deadline);
        Assert.Equal(createdTask.Status, savedTask.Status);
        Assert.Equal(createdTask.Priority, savedTask.Priority);

        await repositoryService.DeleteUserTaskAsync(task.Username, task.ConceptCode);
    }

    [Fact]
    public async Task UpdateUserTask_ValidUpdate_Succeed()
    {
        UserTaskRequest task = new UserTaskRequest("janedoe@testing.com", "HashM", new DateOnly(2026, 11, 30), "InProgress", "High");
        UserTaskResponse createdTask = await repositoryService.SaveUserTaskAsync(task);
        UserTaskResponse savedTask = await repositoryService.GetUserTaskAsync(task.Username, task.ConceptCode);

        Assert.NotNull(savedTask);

        UserTaskRequest taskUpdate = new UserTaskRequest("janedoe@testing.com", "HashM", new DateOnly(2026, 11, 30), "Complete", "High");

        bool didUpdateSucceed = await repositoryService.UpdateUserTaskAsync("janedoe@testing.com","HashM",taskUpdate);
        UserTaskResponse updatedTask = await repositoryService.GetUserTaskAsync("janedoe@testing.com", "HashM");

        Assert.True(didUpdateSucceed);

        Assert.Equal(savedTask.Username, updatedTask.Username);
        Assert.Equal(savedTask.ConceptName, updatedTask.ConceptName);
        Assert.Equal(taskUpdate.Status, updatedTask.Status);

        await repositoryService.DeleteUserTaskAsync(savedTask.Username, taskUpdate.ConceptCode);
    }

    [Fact]
    public async Task UpdateUserTask_InvalidUpdate_Fail() { 
        UserTaskRequest taskUpdate = new UserTaskRequest("johndoe@testing.com", "DoubLnkdLst", new DateOnly(2026, 12, 16), "InProgress", "Low");
        Exception exception = await Assert.ThrowsAsync<ResourceNotFoundException>(async () => await repositoryService.UpdateUserTaskAsync("johndoe@testing.com", "DoubLnkdLst", taskUpdate));
        Assert.Equal($"Resource with username {taskUpdate.Username} and concept code {taskUpdate.ConceptCode} does not exist.", exception.Message);
    }

    [Fact]
    public async Task GetUserTask_ValidCredentials_Succeed() {
        string username = "johndoe@testing.com";
        string conceptCode = "HashM";
        UserTaskResponse taskCreated = await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest(username, conceptCode, new DateOnly(2026, 12, 31), null, "Low")
        );

        UserTaskResponse savedTask = await repositoryService.GetUserTaskAsync(username, conceptCode);
        
        Assert.NotNull(savedTask);
        Assert.Equal(taskCreated.Username, savedTask.Username);
        Assert.Equal(taskCreated.ConceptName, savedTask.ConceptName);

        await repositoryService.DeleteUserTaskAsync(username, conceptCode);
    }

    [Fact]
    public async Task GetUserTask_InvalidCredentials_Fail() {
        string username = "mothofeela@testing.com";
        string conceptCode = "HashS";

        Exception exception = await Assert.ThrowsAsync<ResourceNotFoundException>(async () => await repositoryService.GetUserTaskAsync(username, conceptCode));
        Assert.Equal($"Resource with username {username} and concept code {conceptCode} does not exist.", exception.Message);
    }

    [Fact]
    public async Task GetUserTasks_AllUserTasks_Succeed() {
        String usernameJane = "janedoe@testing.com";
        String usernameJohn = "johndoe@testing.com";
        await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest("janedoe@testing.com", "HashM", new DateOnly(2026, 11, 30), "InProgress", "High")
        );
        await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest("janedoe@testing.com", "ARS", new DateOnly(2026, 12, 2), "InProgress", "Medium")
        );

        List<UserTaskResponse> allUserTasksJane = await repositoryService.GetAllUserTasksAsync(usernameJane);
        List<UserTaskResponse> allUserTasksJohn = await repositoryService.GetAllUserTasksAsync(usernameJohn);

        Assert.NotEmpty(allUserTasksJane);
        Assert.Equal(2, allUserTasksJane.Count);
        Assert.Empty(allUserTasksJohn);

        await repositoryService.DeleteUserTaskAsync(usernameJane, "HashM");
        await repositoryService.DeleteUserTaskAsync(usernameJane, "ARS");
    }

    [Fact]
    public async Task DeleteUserTask_ValidTask_Succeed() {
        String username = "johndoe@testing.com";
        String conceptCode = "HashM";
        await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest(username, conceptCode, new DateOnly(2026, 11, 30), "InProgress", "High")
        );

        bool didDeleteSucceed = await repositoryService.DeleteUserTaskAsync(username, conceptCode);

        Assert.True(didDeleteSucceed);
        Exception exception = await Assert.ThrowsAsync<ResourceNotFoundException>(async () => { await repositoryService.GetUserTaskAsync(username, conceptCode); });
        Assert.Equal($"Resource with username {username} and concept code {conceptCode} does not exist.", exception.Message);
    }

    [Fact]
    public async Task DeleterUserTask_InvalidTask_Fail() {
        string username = "janedoe@testing.com";
        string conceptCode = "CircLnkdLst";

        Exception exception = await Assert.ThrowsAsync<ResourceNotFoundException>(async () => await repositoryService.DeleteUserTaskAsync(username, conceptCode));
        Assert.Equal($"Resource with username {username} and concept code {conceptCode} does not exist.", exception.Message);
    }

    [Fact]
    public async Task DeleteUserTasks_RemoveAll_Succeed() {
        string username = "johndoe@testing.com";
        await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest(username, "HashM", new DateOnly(2026, 11, 30), "InProgress", "High")
        );
        await repositoryService.SaveUserTaskAsync(
            new UserTaskRequest(username, "ARS", new DateOnly(2026, 12, 2), "InProgress", "Medium")
        );

        await repositoryService.DeleteAllUserTasksAsync(username);
        List<UserTaskResponse> remainingTasks = await repositoryService.GetAllUserTasksAsync(username);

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

        await dbContext.Users
            .Where(u => u.Username == "johndoe@testing.com"
                     || u.Username == "janedoe@testing.com")
            .ExecuteDeleteAsync();
        await dbContext.SaveChangesAsync();
        scope.Dispose();
        dbContext.Dispose();
    }

    public async Task InitializeAsync()
    {
        Users user1 = new Users("johndoe@testing.com", "John", "Doe", null);
        Users user2 = new Users("janedoe@testing.com", "Jane", "Doe", null);

        Topics topic = new Topics("06", "Collections", null, null);
        
        Concepts concept1 = new Concepts("ARS", "Arrays", "06", null, null);
        Concepts concept2 = new Concepts("HashM", "HashMaps", "06", null, null);

        dbContext.Users.Add(user1);
        dbContext.Users.Add(user2);
        dbContext.Topics.Add(topic);
        dbContext.Concepts.Add(concept1);
        dbContext.Concepts.Add(concept2);
        await dbContext.SaveChangesAsync();
    }
}
