using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Collections.Generic;
using System.Text;
using Tsebo.Entities;
using Tsebo.Exceptions;
using Tsebo.Repository;
using Tsebo.Services;

namespace Tsebo.Tests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");

            builder.ConfigureServices((context, services) => {
                var connectionString = context.Configuration.GetConnectionString("TseboTestDb");

                services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<ApplicationDbContext>();
                services.RemoveAll<IApplicationRepositoryService>();
                services.RemoveAll<AppRepositoryServiceImpl>();
                services.RemoveAll<GlobalExceptionHandler>();
                // services.RemoveAll<UserManager<Users>>();
                // services.RemoveAll<IUserStore<Users>>();

                services.AddScoped<IApplicationRepositoryService, AppRepositoryServiceImpl>();
                services.AddNpgsql<ApplicationDbContext>(connectionString);
                services.AddExceptionHandler<GlobalExceptionHandler>();
                // services.AddIdentity<Users, IdentityRole<int>>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
            });
        }
    }
}
