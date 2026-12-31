// using Microsoft.AspNetCore.Identity;
// using Microsoft.Extensions.DependencyInjection;
// using Tsebo.Entities;
// using Tsebo.Repository;
// using Tsebo.Services;

// namespace Tsebo.Tests
// {
//     [Collection("ApplicationFactoryCollection")]
//     public class UsersRepoTests : IDisposable
//     {
//         private readonly CustomWebApplicationFactory factory;
//         private readonly IServiceScope scope;
//         private readonly UserManager<Users> userManager;
//         private readonly IUserRepositoryService userRepositoryService;

//         public UsersRepoTests(CustomWebApplicationFactory factory)
//         {
//             this.factory = factory;
//             scope = factory.Services.CreateScope();
//             userRepositoryService = scope.ServiceProvider.GetRequiredService<IUserRepositoryService>();
//             userManager = scope.ServiceProvider.GetRequiredService<UserManager<Users>>();
//         }

//         [Fact]
//         public async Task AddUser_ValidNewUser_Successful()
//         {
//             Users user = new Users("john.doe","johndoe@example.test","John","Doe",null);
//             string password = "!@mJ0hnD0e";

//             IdentityResult result = await userRepositoryService.AddUserAsync(user, password);

//             Assert.True(result.Succeeded);

//             Users savedUser = await userRepositoryService.GetUserByIdAsync(1);

//             Assert.NotNull(savedUser);
//             Assert.Equal(user.UserName, savedUser.UserName);
//             Assert.Equal(user.Email, savedUser.Email);
//             Assert.Equal(user.FirstName, savedUser.FirstName);
//             Assert.Equal(user.LastName, savedUser.LastName);
//         }

//         public void Dispose()
//         {
//             scope.Dispose();
//         }
//     }
// }