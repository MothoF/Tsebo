using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Net.Http.Json;
using System.Text;
using Tsebo.DTOs;
using Tsebo.Entities;
using Tsebo.Repository;

namespace Tsebo.Tests
{
    [Collection("ApplicationFactoryCollection")]
    public class UserTasksApiTests : IAsyncLifetime
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly HttpClient _client;
        private readonly string _baseUrl = "/tasks";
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
            await dbContext.Concepts
            .Where(c => c.ConceptCode == "ARS"
                     || c.ConceptCode == "HashM"
                     || c.ConceptCode == "FL"
                     || c.ConceptCode == "FEL"
                     || c.ConceptCode == "WL"
                     || c.ConceptCode == "DWL")
            .ExecuteDeleteAsync();

            await dbContext.Topics
                .Where(t => t.TopicCode == "06"
                        || t.TopicCode == "04")
                .ExecuteDeleteAsync();

            await dbContext.Users
                .Where(u => u.Username == "mothofeela@testing.com"
                         || u.Username == "umuntunje@testing.com")
                .ExecuteDeleteAsync();

            await dbContext.SaveChangesAsync();
            _scope.Dispose();
            dbContext.Dispose();
        }

        [Fact]
        public async Task GetAllTasks()
        {
            string url = _baseUrl + "/mothofeela@testing.example";
            List<UserTaskResponse> response = new List<UserTaskResponse>();

            try
            {
                response = await _client.GetFromJsonAsync<List<UserTaskResponse>>(url);
            } catch (NotImplementedException e)
            {

            } finally
            {
                Assert.NotNull(response);
                Assert.NotEmpty(response);
            }

        }

        public async Task InitializeAsync()
        {
            List<Users> users = [
                new Users("mothofeela@testing.example", "Motho", "Feela", null),
                new Users("umuntunje@testing.example", "Umuntu", "Nje", null)
            ];

            List<Topics> topics = [
                new Topics("06", "Collections", null, null),
                new Topics("04", "Loops", null, null)
            ];

            List<Concepts> concepts = [
                new Concepts("ARS", "Arrays", "06", null, null),
                new Concepts("HashM", "HashMaps", "06", null, null),
                new Concepts("WL", "While Loops", "04", null, null),
                new Concepts("DWL", "Do-While Loops", "04", null, null),
                new Concepts("FL", "For Loops", "04", null, null),
                new Concepts("FEL", "For-Each Loops", "04", null, null)
            ];

            dbContext.Users.AddRange(users);
            dbContext.Topics.AddRange(topics);
            dbContext.Concepts.AddRange(concepts);
      
            await dbContext.SaveChangesAsync();
        }
    }
}
