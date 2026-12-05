using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using Tsebo.DTOs;

namespace Tsebo.Tests
{
    [Collection("ApplicationFactoryCollection")]
    public class UserTasksApiTests
    {
        private readonly CustomWebApplicationFactory _factory;
        private readonly HttpClient _client;
        private readonly string _baseUrl = "/tasks";

        public UserTasksApiTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task GetAllTasks()
        {
            List<UserTaskResponse> response = new List<UserTaskResponse>();
            try
            {
                response = await _client.GetFromJsonAsync<List<UserTaskResponse>>(_baseUrl);
            } catch (NotImplementedException e)
            {

            } finally
            {
                Assert.NotNull(response);
                Assert.NotEmpty(response);
            }

        }
    }
}
