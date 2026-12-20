using Tsebo.Exceptions;
using Tsebo.Repository;
using Tsebo.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("TseboPrimaryDb");

builder.Services.AddNpgsql<ApplicationDbContext>(connectionString, optionsAction: options =>
{
    options.UseSeeding((context, _) =>
    {
        DataSeeder.Seeding((ApplicationDbContext)context);
    });

    options.UseAsyncSeeding( async (context, _, cancellationToken) =>
    {
        await DataSeeder.SeedingAsync((ApplicationDbContext)context, cancellationToken);
    });
});

builder.Services.AddScoped<IApplicationRepositoryService, AppRepositoryServiceImpl>();
builder.Services.AddControllers();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();


var app = builder.Build();

app.UseExceptionHandler();
app.AutoUpdateDatabase();
app.MapControllers();
app.Run();
public partial class Program{}
