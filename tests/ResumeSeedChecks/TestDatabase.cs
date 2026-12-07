using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Npgsql;
using SinaHM.Data;

namespace SinaHM.ResumeSeedChecks;

// Every scenario creates its own database. The database in the supplied connection string is never changed.
internal sealed class TestDatabase(string serverConnection) : IAsyncDisposable
{
    private readonly string _connectionString = new NpgsqlConnectionStringBuilder(serverConnection)
    {
        Database = $"sinahm_seed_checks_{Guid.NewGuid():N}",
        Pooling = false,
    }.ConnectionString;

    public SinaHMDbContext Open(params IInterceptor[] interceptors)
    {
        var options = new DbContextOptionsBuilder<SinaHMDbContext>()
            .UseNpgsql(_connectionString)
            .AddInterceptors(interceptors)
            .Options;
        return new SinaHMDbContext(options);
    }

    public async Task InitializeAsync()
    {
        await using var context = Open();
        await context.Database.MigrateAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await using var context = Open();
        await context.Database.EnsureDeletedAsync();
    }
}
