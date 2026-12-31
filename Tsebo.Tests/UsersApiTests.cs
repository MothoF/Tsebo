// using System.Net;
// using System.Net.Http.Json;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Identity;
// using Microsoft.Extensions.DependencyInjection;
// using Tsebo.Entities;
// using Tsebo.Repository;

// namespace Tsebo.Tests
// {
//     [Collection("ApplicationFactoryCollection")]
//     public class UsersApiTests
//     {
//         private readonly CustomWebApplicationFactory factory;
//         private readonly UserManager<Users> userManager;
//         // private readonly IServiceScope scope;
//         // private readonly ApplicationDbContext dbContext;
//         private readonly HttpClient client;

//         public UsersApiTests(CustomWebApplicationFactory factory, UserManager<Users> userManager)
//         {
//             this.factory = factory;
//             client = this.factory.CreateClient();
//             // scope = this.factory.Services.CreateScope();
//             // dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
//             this.userManager = userManager;

//         }

//         [Fact]
//         public async Task SaveUser()
//         {
//             Users user = new Users("john.doe","John","Doe", null);

//             HttpResponseMessage postResponse = await client.PostAsJsonAsync("/Users",user);

//             Assert.Equal(HttpStatusCode.Created,postResponse.StatusCode);
//             Assert.NotNull(postResponse.Headers.Location);
//         }
//     }
// }