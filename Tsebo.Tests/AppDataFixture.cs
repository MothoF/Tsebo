
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tsebo.Entities;
using Tsebo.Repository;

namespace Tsebo.Tests
{
    public class AppDataFixture : IAsyncLifetime
    {
        public CustomWebApplicationFactory factory {get; }
        private readonly IServiceScope scope;
        private readonly ApplicationDbContext dbContext;

        public AppDataFixture()
        {
            this.factory = new CustomWebApplicationFactory();
            scope = this.factory.Services.CreateScope();
            dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        }
        public async Task DisposeAsync()
        {

            await dbContext.Users
                .Where(u => u.Id == 1
                         || u.Id == 2
                         || u.Id == 4
                         || u.Id == 3)
                .ExecuteDeleteAsync();

            await dbContext.SaveChangesAsync();
            await dbContext.Database.EnsureDeletedAsync();
            scope.Dispose();
        }

        public async Task InitializeAsync()
        {
            dbContext.ChangeTracker.Clear();
            List<Users> users = [
                new Users("johndoe@testing.com","John","Doe", null), //4 - 1
                new Users("janedoe@testing.com","Jane","Doe", null), //3 - 2
                new Users("mothofeela@testing.example", "Motho", "Feela", null), //1 - 3
                new Users("umuntunje@testing.example", "Umuntu", "Nje", null) //2 - 4
            ];

            dbContext.Users.AddRange(users);
            await dbContext.SaveChangesAsync();
        }
    }
}