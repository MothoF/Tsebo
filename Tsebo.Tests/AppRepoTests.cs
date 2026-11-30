namespace Tsebo.Tests;

using Tsebo.Services;
using Tsebo.Entities;
using Microsoft.EntityFrameworkCore;
using Tsebo.Repository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

public class AppRepoTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly IApplicationRepositoryService repositoryService;
    private readonly CustomWebApplicationFactory factory;
    private ApplicationDbContext dbContext;

    public AppRepoTests(CustomWebApplicationFactory factory)
    {
        this.factory = factory;
        var scope = this.factory.Services.CreateScope();
        this.repositoryService = scope.ServiceProvider.GetRequiredService<IApplicationRepositoryService>();
        this.dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    }

    [Fact]
    public async Task AddUserTask_ValidUserTask_Succeed()
    {
        UserTasks task = new UserTasks("johndoe@testing.com", null, "ARS", null, new DateOnly(2026, 12, 15), "InProgress","Medium");

        UserTasks createdTask = await repositoryService.SaveUserTaskAsync(task);

        Assert.NotNull(createdTask);
        Assert.Equal(task.Username, createdTask.Username);
        Assert.Equal(task.ConceptCode, createdTask.ConceptCode);
        Assert.Equal(task.Deadline, createdTask.Deadline);
        Assert.Equal(task.Status, createdTask.Status);
        Assert.Equal(task.Priority, createdTask.Priority);
    }

    [Fact]
    public async Task UpdateUserTask_ValidUpdate_Succeed()
    {
        UserTasks task = new UserTasks("janedoe@testing.com", null, "HashM", null, new DateOnly(2026, 11, 30), "InProgress", "High");
        UserTasks createdTask = await repositoryService.SaveUserTaskAsync(task);

        Assert.NotNull(createdTask);

        UserTasks taskUpdate = new UserTasks("janedoe@testing.com", null, "HashM", null, new DateOnly(2026, 11, 30), "Complete", "High");

        bool didUpdateSucceed = await repositoryService.UpdateUserTaskAsync("janedoe@testing.com","HashM",taskUpdate);

        Assert.True(didUpdateSucceed);

        Assert.Equal(taskUpdate.Username, createdTask.Username);
        Assert.Equal(taskUpdate.ConceptCode, createdTask.ConceptCode);
        Assert.Equal(taskUpdate.Status, createdTask.Status);
    }

    [Fact]
    public async Task UpdateUserTask_InvalidUpdate_Fail() { 
        UserTasks taskUpdate = new UserTasks("johndoe@testing.com", null, "DoubLnkdLst", null, new DateOnly(2026, 12, 16), "InProgress", "Low");

        bool didUpdateSucceed = await repositoryService.UpdateUserTaskAsync("johndoe@testing.com", "DoubLnkdLst",taskUpdate);

        Assert.False(didUpdateSucceed);
    }

    [Fact]
    public async Task GetUserTask_ValidCredentials_Succeed() {
        string username = "johndoe@testing.com";
        string conceptCode = "HashM";
        UserTasks taskCreated = await repositoryService.SaveUserTaskAsync(
            new UserTasks(username, null, conceptCode, null, new DateOnly(2026, 12, 31), null, "Low")
        );

        UserTasks task = await repositoryService.GetUserTaskAsync(username, conceptCode);
        
        Assert.NotNull(task);
        Assert.Equal(taskCreated.Username, task.Username);
        Assert.Equal(taskCreated.ConceptCode, task.ConceptCode);

    }

    [Fact]
    public async Task GetUserTask_InvalidCredentials_Fail() {
        string username = "mothofeela@testing.com";
        string conceptCode = "HashS";

        UserTasks task = await repositoryService.GetUserTaskAsync(username, conceptCode);
        
        Assert.Null(task);
        
    }

    [Fact]
    public async Task GetUserTasks_AllUserTasks_Succeed() {
        String usernameJane = "janedoe@testing.com";
        String usernameJohn = "johndoe@testing.com";
        await repositoryService.SaveUserTaskAsync(
            new UserTasks("janedoe@testing.com", null, "HashM", null, new DateOnly(2026, 11, 30), "InProgress", "High")
        );
        await repositoryService.SaveUserTaskAsync(
            new UserTasks("janedoe@testing.com", null, "ARS", null, new DateOnly(2026, 12, 2), "InProgress", "Medium")
        );

        List<UserTasks> allUserTasksJane = await repositoryService.GetAllUserTasksAsync(usernameJane);
        List<UserTasks> allUserTasksJohn = await repositoryService.GetAllUserTasksAsync(usernameJohn);

        Assert.NotEmpty(allUserTasksJane);
        Assert.Equal(2, allUserTasksJane.Count);
        Assert.Empty(allUserTasksJohn);
    }

    [Fact]
    public async Task DeleteUserTask_ValidTask_Succeed() {
        String username = "johndoe@testing.com";
        String conceptCode = "HashM";
        await repositoryService.SaveUserTaskAsync(
            new UserTasks(username, null, conceptCode, null, new DateOnly(2026, 11, 30), "InProgress", "High")
        );

        bool didDeleteSucceed = await repositoryService.DeleteUserTaskAsync(username, conceptCode);
        UserTasks? deletedTask = await repositoryService.GetUserTaskAsync(username, conceptCode);

        Assert.True(didDeleteSucceed);
        Assert.Null(deletedTask);
    }

    [Fact]
    public async Task DeleterUserTask_InvalidTask_Fail() {
        string username = "janedoe@testing.com";
        string conceptCode = "CircLnkdLst";

        bool didDeleteSucceed = await repositoryService.DeleteUserTaskAsync(username, conceptCode);
        UserTasks? deletedTask = await repositoryService.GetUserTaskAsync(username, conceptCode);

        Assert.False(didDeleteSucceed);
        Assert.Null(deletedTask);
    }

    [Fact]
    public async Task DeleteUserTasks_RemoveAll_Succeed() {
        string username = "janedoe@testing.com";
        await repositoryService.SaveUserTaskAsync(
            new UserTasks("janedoe@testing.com", null, "HashM", null, new DateOnly(2026, 11, 30), "InProgress", "High")
        );
        await repositoryService.SaveUserTaskAsync(
            new UserTasks("janedoe@testing.com", null, "ARS", null, new DateOnly(2026, 12, 2), "InProgress", "Medium")
        );

        bool didDeleteSucceed = await repositoryService.DeleteAllUserTasksAsync(username);
        List<UserTasks> deletedTasks = await repositoryService.GetAllUserTasksAsync(username);

        Assert.True(didDeleteSucceed);
        Assert.Empty(deletedTasks);
    }
    public async Task DisposeAsync()
    {
        var user1 = dbContext.Users.Find("johndoe@testing.com");
        var user2 = dbContext.Users.Find("janedoe@testing.com");
        var topic = dbContext.Topics.Find("06");
        var concept1 = dbContext.Concepts.Find("ARS");
        var concept2 = dbContext.Concepts.Find("HashM");

        dbContext.Users.Remove(user1!);
        dbContext.Users.Remove(user2!);
        dbContext.Topics.Remove(topic!);
        dbContext.Concepts.Remove(concept1!);
        dbContext.Concepts.Remove(concept2!);
        await dbContext.SaveChangesAsync();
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
