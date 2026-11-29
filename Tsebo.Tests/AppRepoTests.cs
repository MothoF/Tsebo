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
        var scope = factory.Services.CreateScope();
        this.repositoryService = scope.ServiceProvider.GetRequiredService<IApplicationRepositoryService>();
        this.dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    }

    [Fact]
    public async Task AddUserTask_ValidUserTask_Succeed()
    {
        UserTasks task = new UserTasks("johndoe@testing.com", null, "ARS", null, new DateOnly(2026, 12, 15), "InProgress","Medium");

        UserTasks createdTask = (UserTasks) await repositoryService.CreateUserTasksAsync(task);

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
        UserTasks createdTask = (UserTasks) await repositoryService.CreateUserTasksAsync(task);

        Assert.NotNull(createdTask);

        UserTasks taskUpdate = new UserTasks("janedoe@testing.com", null, "HashM", null, new DateOnly(2026, 11, 30), "Complete", "High");
        bool didUpdateSucceed = false;

        try
        {
            didUpdateSucceed = await repositoryService.UpdateUserTasksAsync(taskUpdate);
        }
        catch (NotImplementedException e)
        {

        }
        finally
        {

            Assert.True(didUpdateSucceed);
        }
    }

    [Fact]
    public async Task GetUserTask_ValidCredentials_Succeed() {
        string username = "janedoe@testing.com";
        string conceptCode = "HashM";

        UserTasks task = null;
        try
        {
            task = repositoryService.GetUserTaskByIdAsync(username, conceptCode).Result;
        } catch (NotImplementedException e)
        {

        } finally
        {
            Assert.NotNull(task);
            Assert.Equal(username, task.Username);
            Assert.Equal(conceptCode, task.ConceptCode);
        }

    }

    [Fact]
    public async Task GetUserTask_InvalidCredentials_Fail() {
        string username = "mothofeela@testing.com";
        string conceptCode = "HashS";

        UserTasks task = null;
        try
        {
            task = repositoryService.GetUserTaskByIdAsync(username, conceptCode).Result;
        }
        catch (NotImplementedException e)
        {

        }
        finally
        {
            Assert.Null(task);
        }
    }

    public async Task DisposeAsync()
    {
        var user1 = dbContext.Users.Find("johndoe@testing.com");
        var user2 = dbContext.Users.Find("janedoe@testing.com");
        var topic = dbContext.Topics.Find("06");
        var concept1 = dbContext.Concepts.Find("ARS");
        var concept2 = dbContext.Concepts.Find("HashM");

        dbContext.Users.Remove(user1!);
        //await dbContext.SaveChangesAsync();
        dbContext.Users.Remove(user2!);
        //await dbContext.SaveChangesAsync();
        dbContext.Topics.Remove(topic!);
        //await dbContext.SaveChangesAsync();
        dbContext.Concepts.Remove(concept1!);
        //await dbContext.SaveChangesAsync();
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
        await dbContext.SaveChangesAsync();
        dbContext.Users.Add(user2);
        //await dbContext.SaveChangesAsync();
        dbContext.Topics.Add(topic);
        //await dbContext.SaveChangesAsync();
        dbContext.Concepts.Add(concept1);
        //await dbContext.SaveChangesAsync();
        dbContext.Concepts.Add(concept2);
        await dbContext.SaveChangesAsync();
    }
}
