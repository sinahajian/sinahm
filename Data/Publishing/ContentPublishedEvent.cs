namespace SinaHM.Data.Publishing;

/// <summary>Durable outbox entry, committed atomically with a content change.</summary>
public sealed class ContentPublishedEvent
{
    public long Id { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}
