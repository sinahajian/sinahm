using SinaHM.Application;
using SinaHM.Data;
using SinaHM.Infrastructure;
using SinaHM.Presentation.Api.Endpoints;
using SinaHM.Presentation.Api.Setup;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is missing.");

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddData(connectionString)
    .AddJwtAuthentication()
    .AddLoginRateLimiting();

builder.Services.AddProxySupport(builder.Configuration);
builder.Services.AddHealthChecks().AddDbContextCheck<SinaHMDbContext>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseProxySupport();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapHealthChecks("/health");
app.MapPublicEndpoints();   // queries – everyone
app.MapAuthEndpoints();     // login
app.MapAdminEndpoints();    // commands – JWT required

await app.MigrateDatabaseAsync();
await app.SeedAdminUserAsync();
await app.SeedPortfolioAsync();

app.Run();

// Lets integration tests use WebApplicationFactory<Program>.
public partial class Program;
