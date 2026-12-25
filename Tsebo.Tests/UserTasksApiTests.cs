using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using Tsebo.DTOs;
using Tsebo.Entities;
using Tsebo.Exceptions;
using Tsebo.Repository;

namespace Tsebo.Tests
{
    [Collection("ApplicationFactoryCollection")]
    public class UserTasksApiTests : IAsyncLifetime
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly HttpClient _client;
        private readonly ApplicationDbContext dbContext;
        private readonly IServiceScope _scope;

        public UserTasksApiTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
            _scope = _factory.Services.CreateScope();
            dbContext = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        }

        public async Task DisposeAsync()
        {
            await dbContext.UserTasks
                .Where(ut => ut.UserId == 1
                          || ut.UserId == 2
                          || ut.UserId == 3
                          || ut.UserId == 4)
                .ExecuteDeleteAsync();

            await dbContext.Concepts
            .Where(c => c.ConceptCode == "ARS"
                     || c.ConceptCode == "HashM"
                     || c.ConceptCode == "FL"
                     || c.ConceptCode == "FEL"
                     || c.ConceptCode == "WL"
                     || c.ConceptCode == "DWL"
                     || c.ConceptCode == "DLL")
            .ExecuteDeleteAsync();

            await dbContext.Topics
                .Where(t => t.TopicCode == "06"
                        || t.TopicCode == "04")
                .ExecuteDeleteAsync();

            await dbContext.Users
                .Where(u => u.Id == 1
                         || u.Id == 2
                         || u.Id == 4
                         || u.Id == 3)
                .ExecuteDeleteAsync();

            await dbContext.SaveChangesAsync();
            _scope.Dispose();
            dbContext.Dispose();
        }



        [Theory]
        [InlineData("/tasks/1")]
        [InlineData("/tasks/2")]
        public async Task GetAllTasks_SingleTask_Successful(string url)
        {
            List<UserTaskResponse>? tasks = new List<UserTaskResponse>();

            HttpResponseMessage response = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            tasks = await response.Content.ReadFromJsonAsync<List<UserTaskResponse>>();

            Assert.NotNull(tasks);
            Assert.NotEmpty(tasks);
            Assert.Single(tasks);

        }

        [Fact]
        public async Task GetAllTasks_MultipleTasks_Successful()
        {
            string url = "/tasks/3";
            List<UserTaskResponse>? tasks = new List<UserTaskResponse>();

            HttpResponseMessage response = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            tasks = await response.Content.ReadFromJsonAsync<List<UserTaskResponse>>();

            Assert.NotNull(tasks);
            Assert.NotEmpty(tasks);
            Assert.Equal(2, tasks.Count);
        }

        [Fact]
        public async Task GetAllTasks_NoTasks_Successful()
        {
            string url = "/tasks/4";
            List<UserTaskResponse>? tasks = new List<UserTaskResponse>();

            HttpResponseMessage response = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            tasks = await response.Content.ReadFromJsonAsync<List<UserTaskResponse>>();

            Assert.NotNull(tasks);
            Assert.Empty(tasks);
        }

        [Fact]
        public async Task GetAllTasks_InvalidUserNonExistent_Fail() {
            string url = "/tasks/5";

            HttpResponseMessage response = await _client.GetAsync(url);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetTask_ValidTask_Successful()
        {
            string url = "/tasks?userid=3&conceptcode=DWL";

            HttpResponseMessage response = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            UserTaskResponse? task = await response.Content.ReadFromJsonAsync<UserTaskResponse>();

            Assert.NotNull(task);
            Assert.Equal("janedoe@testing.com", task.UserName);
            Assert.Equal("Do-While Loops",task.ConceptName);
            Assert.Equal("Completed", task.Status);
            Assert.Equal("High", task.Priority);
            Assert.Equal(new DateOnly(2026, 12, 5), task.Deadline);
        }

        [Theory]
        [InlineData("/tasks?userid=1&conceptcode=DLL")]
        [InlineData("/tasks?userid=2&conceptcode=HashM")]
        public async Task GetTask_InvalidTaskNotFound_Fail(string url)
        {
            HttpResponseMessage response = await _client.GetAsync(url);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task SaveTask_ValidTask_Successful()
        {
            string urlPost = "/tasks";
            UserTaskRequest inputTask = new UserTaskRequest(4,"FEL",null, "ToBeStarted",null);

            HttpResponseMessage postResponse = await _client.PostAsJsonAsync(urlPost, inputTask);

            Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

            string urlGet = "/tasks?userid=4&conceptcode=FEL";

            HttpResponseMessage getResponse = await _client.GetAsync(urlGet);

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            UserTaskResponse? createdTask = await getResponse.Content.ReadFromJsonAsync<UserTaskResponse>();
            UserTasks? createdTaskEntity = await dbContext.UserTasks.FindAsync(inputTask.UserId, inputTask.ConceptCode);

            Assert.NotNull(createdTask);
            Assert.NotNull(createdTaskEntity);
            Assert.Equal(inputTask.UserId, createdTaskEntity.UserId);
            Assert.Equal(createdTaskEntity.Concept!.ConceptName, createdTask.ConceptName);
            Assert.Null(createdTask.Deadline);
            Assert.Null(createdTask.Priority);
            Assert.Equal(inputTask.Status, createdTask.Status);

            string urlDelete = "/tasks?userid=4&conceptcode=FEL";
            HttpResponseMessage deleteResponse = await _client.DeleteAsync(urlDelete);
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        }

        [Fact]
        public async Task SaveTask_InvalidTaskDuplicate_Fail()
        {
            string url = "/tasks";
            UserTaskRequest inputTask = new UserTaskRequest(2, "ARS", null, "InProgress", null);

            HttpResponseMessage response = await _client.PostAsJsonAsync(url, inputTask);

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Theory]
        [InlineData(3)]
        [InlineData(1)]
        [InlineData(2)]
        public async Task DeleteAllTasks_ValidDelete_Successful(int userid)
        {
            string url = $"/tasks/{userid}";

            HttpResponseMessage response = await _client.DeleteAsync(url);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            HttpResponseMessage getResponse = await _client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            List<UserTaskResponse>? tasks = await getResponse.Content.ReadFromJsonAsync<List<UserTaskResponse>>();

            Assert.NotNull(tasks);
            Assert.Empty(tasks);
        }

        [Theory]
        [InlineData(6)]
        [InlineData(7)]
        public async Task DeleteAllTasks_InvalidDeleteUserUnknown_Fail(int userid)
        {
            string url = $"/tasks/{userid}";

            HttpResponseMessage response = await _client.DeleteAsync(url);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Theory]
        [InlineData(3,"DLL")]
        [InlineData(1, "HashM")]
        public async Task DeleteTask_ValidDelete_Successful(int userid, string conceptCode)
        {
            string urlDelete = $"/tasks?userid={userid}&conceptcode={conceptCode}";
            string urlGetAll = $"/tasks/{userid}";
            string urlGetDeleted = urlDelete;

            HttpResponseMessage preDeleteGetAllResponse = await _client.GetAsync(urlGetAll);
            Assert.Equal(HttpStatusCode.OK, preDeleteGetAllResponse.StatusCode);
            List<UserTaskResponse>? tasksPreDelete = await preDeleteGetAllResponse.Content.ReadFromJsonAsync<List<UserTaskResponse>>();

            HttpResponseMessage deleteResponse = await _client.DeleteAsync(urlDelete);
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            HttpResponseMessage postDeleteGetAllResponse = await _client.GetAsync(urlGetAll);
            Assert.Equal(HttpStatusCode.OK, postDeleteGetAllResponse.StatusCode);
            List<UserTaskResponse>? tasksPostDelete = await postDeleteGetAllResponse.Content.ReadFromJsonAsync<List<UserTaskResponse>>();

            HttpResponseMessage getDeletedResponse = await _client.GetAsync(urlGetDeleted);

            Assert.NotNull(tasksPostDelete);
            Assert.NotNull(tasksPreDelete);
            Assert.True(tasksPostDelete.Count == tasksPreDelete.Count - 1);
            Assert.Equal(HttpStatusCode.NotFound, getDeletedResponse.StatusCode);
        }

        [Theory]
        [InlineData(3, "DLA")]
        [InlineData(8, "ARS")]
        public async Task DeleteTask_InvalidDeleteUnknownParameters_Fail(int userid, string conceptCode)
        {
            string url = $"/tasks?userid={userid}&conceptcode={conceptCode}";
            HttpResponseMessage response = await _client.DeleteAsync(url);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task UpdateTask_ValidUpdate_Successful()
        {
            int userid = 1;
            string conceptCode = "HashM";
            UserTaskRequest taskUpdate = new UserTaskRequest(userid, conceptCode, new DateOnly(2026, 12, 15), "InProgress", "High");
            string url = $"/tasks?userid={userid}&conceptcode={conceptCode}";

            HttpResponseMessage updateResponse = await _client.PutAsJsonAsync(url, taskUpdate);
            Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

            HttpResponseMessage getResponse = await _client.GetAsync(url);
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            UserTasks? updatedTaskEntity = await dbContext.UserTasks.FindAsync(userid, conceptCode);
            UserTaskResponse? updatedTask = await getResponse.Content.ReadFromJsonAsync<UserTaskResponse>();

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            Assert.NotNull(updatedTaskEntity);
            Assert.NotNull(updatedTask);
            Assert.Equal(taskUpdate.UserId, updatedTaskEntity.UserId);
            Assert.Equal(updatedTaskEntity.Concept!.ConceptName, updatedTask.ConceptName);
            Assert.Equal(taskUpdate.Status, updatedTask.Status);
        }

        [Theory]
        [InlineData(9, "HashM")]
        [InlineData(2, "HashM")]
        public async Task UpdateTask_InvalidUpdateUnknownParameters_Fail(int userid, string conceptCode)
        {
            UserTaskRequest taskUpdate = new UserTaskRequest(userid, conceptCode, new DateOnly(2027, 12, 15), "InProgress", "Low");
            string url = $"/tasks?userid={userid}&conceptcode={conceptCode}";

            HttpResponseMessage updateResponse = await _client.PutAsJsonAsync(url, taskUpdate);
            Assert.Equal(HttpStatusCode.NotFound, updateResponse.StatusCode);
        }

        public async Task InitializeAsync()
        {
            List<Users> users = [
                new Users("mothofeela@testing.example", "Motho", "Feela", null), //1
                new Users("umuntunje@testing.example", "Umuntu", "Nje", null), //2
                new Users("janedoe@testing.com","Jane","Doe", null), //3
                new Users("johndoe@testing.com","John","Doe", null) //4
            ];

            List<Topics> topics = [
                new Topics("06", "Collections", null, null),
                new Topics("04", "Loops", null, null)
            ];

            List<Concepts> concepts = [
                new Concepts("ARS", "Arrays", "06", null, null),
                new Concepts("HashM", "HashMaps", "06", null, null),
                new Concepts("DLL", "Doubly Linked Lists", "06", null, null),
                new Concepts("WL", "While Loops", "04", null, null),
                new Concepts("DWL", "Do-While Loops", "04", null, null),
                new Concepts("FL", "For Loops", "04", null, null),
                new Concepts("FEL", "For-Each Loops", "04", null, null)
            ];

            List<UserTasks> tasks = [
                new UserTasks(1, null, "HashM", null, new DateOnly(2026, 12, 15), "ToBeStarted", "High"),
                new UserTasks(2, null, "ARS", null, new DateOnly(2027, 01, 5), "InProgress", "Low"),
                new UserTasks(3, null, "DWL", null, new DateOnly(2026, 12, 5), "Completed", "High"),
                new UserTasks(3, null, "DLL", null, new DateOnly(2026, 12, 10), "InProgress", "Medium")
            ];

            dbContext.Users.AddRange(users);
            dbContext.Topics.AddRange(topics);
            dbContext.Concepts.AddRange(concepts);
            dbContext.UserTasks.AddRange(tasks);
      
            await dbContext.SaveChangesAsync();
        }
    }
}
