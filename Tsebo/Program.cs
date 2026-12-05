using Tsebo.Repository;
using Tsebo.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("TseboPrimaryDb");
builder.Services.AddNpgsql<ApplicationDbContext>(connectionString);
builder.Services.AddScoped<IApplicationRepositoryService, AppRepositoryServiceImpl>();
builder.Services.AddControllers();

var app = builder.Build();

app.AutoUpdateDatabase();
app.MapControllers();
app.Run();
public partial class Program{}
