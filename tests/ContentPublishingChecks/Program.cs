using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using SinaHM.Data;
using SinaHM.Data.Publishing;
using SinaHM.Domain.Entities;
using SinaHM.Presentation.Api.Publishing;

var connection = Environment.GetEnvironmentVariable("PUBLISH_TEST_CONNECTION")
    ?? throw new InvalidOperationException("Set PUBLISH_TEST_CONNECTION to an isolated PostgreSQL server; a random test database is created and deleted.");
var settings = Options.Create(new ContentPublishingOptions
{
    Enabled = true, Repository = "test-owner/test-repository", GitHubToken = "fake-test-token", QuietPeriodSeconds = 30,
});
var clock = new TestClock();
var dbOptions = new DbContextOptionsBuilder<SinaHMDbContext>().UseNpgsql(new NpgsqlConnectionStringBuilder(connection)
{
    Database = $"sinahm_publish_checks_{Guid.NewGuid():N}", Pooling = true,
}.ConnectionString).Options;
SinaHMDbContext Open(bool enabled = true) => new(dbOptions, enabled ? settings : Options.Create(new ContentPublishingOptions()), clock);
async Task<int> Pending() { await using var db = Open(); return await db.ContentPublishedEvents.CountAsync(); }
var handler = new FakeGitHubHandler();
using var client = new HttpClient(handler);
ContentPublishQueue Queue(SinaHMDbContext db) => new(db, new GitHubContentDispatch(client, settings), settings, clock);
void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
async Task AddBook(string title)
{
    await using var db = Open();
    db.FavoriteBooks.Add(new FavoriteBook { Author = title, CoverImageUrl = "/media/test.jpg" });
    await db.SaveChangesAsync();
}
try
{
    await using (var db = Open())
    {
        await db.Database.MigrateAsync();
        Check(!db.Database.HasPendingModelChanges(), "Migration must match the runtime model.");
        db.Users.Add(new User { UserName = "admin", HashedPassword = "fake-hash" });
        await db.SaveChangesAsync();
    }
    Check(await Pending() == 0, "Account changes must not publish content.");
    await using (var db = Open(false))
    {
        db.FavoriteBooks.Add(new FavoriteBook { CoverImageUrl = "/media/disabled.jpg" });
        await db.SaveChangesAsync();
    }
    Check(await Pending() == 0, "Disabled publishing must not accumulate events.");
    Console.WriteLine("PASS user changes and disabled publishing do not dispatch");

    await using (var db = Open())
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        db.FavoriteBooks.Add(new FavoriteBook { CoverImageUrl = "/media/rollback.jpg" });
        await db.SaveChangesAsync();
        await transaction.RollbackAsync();
    }
    Check(await Pending() == 0, "Rolled-back content must not publish an event.");
    await using (var db = Open())
    {
        db.SupportedLanguages.Add(new SupportedLanguage { Code = "en", IsDefault = true });
        await db.SaveChangesAsync();
        await db.ContentPublishedEvents.ExecuteDeleteAsync();
        db.SupportedLanguages.Add(new SupportedLanguage { Code = "en" });
        try { await db.SaveChangesAsync(); throw new Exception("Expected duplicate-language failure."); }
        catch (DbUpdateException) { }
        Check(!db.ChangeTracker.Entries<ContentPublishedEvent>().Any(e => e.State == EntityState.Added), "Failed saves must detach the attempted event.");
    }
    Check(await Pending() == 0, "Failed saves must not commit an event.");
    Console.WriteLine("PASS content and events commit or roll back together");

    await AddBook("first");
    await AddBook("second");
    Check(await Pending() == 2, "Events must survive disposing request DbContexts.");
    await using (var db = Open()) Check(!await Queue(db).PublishPendingAsync(default), "Quick edits should wait for the quiet period.");
    Check(handler.Requests == 0, "Quiet period should not send HTTP requests.");
    clock.Advance(31);
    handler.Status = HttpStatusCode.ServiceUnavailable;
    await using (var db = Open())
    {
        try { await Queue(db).PublishPendingAsync(default); throw new Exception("Expected GitHub failure."); }
        catch (HttpRequestException) { }
    }
    Check(await Pending() == 2, "GitHub failure must retain events for retry.");
    handler.Status = HttpStatusCode.NoContent;
    await using (var db = Open()) Check(await Queue(db).PublishPendingAsync(default), "Retry should dispatch the batch.");
    Check(await Pending() == 0 && handler.Requests == 2, "Two edits should coalesce into one successful dispatch after retry.");
    Check(handler.Payload!.Contains("content-published") && !handler.Payload.Contains("first"), "Payload must contain only event metadata.");
    Console.WriteLine("PASS debounce, durable retry and coalescing");

    await AddBook("before dispatch");
    clock.Advance(31);
    handler.DuringRequest = async () => await AddBook("during dispatch");
    await using (var db = Open()) Check(await Queue(db).PublishPendingAsync(default), "Dispatch should succeed.");
    Check(await Pending() == 1, "A new change during dispatch must remain pending.");
    handler.DuringRequest = null;
    clock.Advance(31);
    var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    handler.DuringRequest = async () => { entered.SetResult(); await release.Task; };
    await using (var first = Open())
    await using (var second = Open())
    {
        var firstRun = Queue(first).PublishPendingAsync(default);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Check(!await Queue(second).PublishPendingAsync(default), "A second replica should not dispatch a locked batch.");
        release.SetResult();
        Check(await firstRun, "First replica should finish dispatching.");
    }
    Check(await Pending() == 0, "Successful dispatch must drain selected events.");
    Console.WriteLine("PASS edits during dispatch and replica locking");
    Console.WriteLine("All content-publishing PostgreSQL checks passed.");
}
finally
{
    await using var db = Open(false);
    await db.Database.EnsureDeletedAsync();
}

sealed class TestClock : TimeProvider
{
    private DateTimeOffset now = DateTimeOffset.UtcNow;
    public override DateTimeOffset GetUtcNow() => now;
    public void Advance(int seconds) => now = now.AddSeconds(seconds);
}

sealed class FakeGitHubHandler : HttpMessageHandler
{
    public int Requests { get; private set; }
    public string? Payload { get; private set; }
    public HttpStatusCode Status { get; set; } = HttpStatusCode.NoContent;
    public Func<Task>? DuringRequest { get; set; }
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests++;
        if (request.RequestUri?.AbsoluteUri != "https://api.github.com/repos/test-owner/test-repository/dispatches"
            || request.Headers.Authorization?.Parameter != "fake-test-token"
            || request.Method != HttpMethod.Post)
            throw new Exception("Incorrect GitHub dispatch request.");
        Payload = await request.Content!.ReadAsStringAsync(cancellationToken);
        using var payload = JsonDocument.Parse(Payload);
        if (payload.RootElement.GetProperty("event_type").GetString() != "content-published") throw new Exception("Wrong event type.");
        if (DuringRequest is not null) await DuringRequest();
        return new HttpResponseMessage(Status);
    }
}
