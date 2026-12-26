using CubaCorpPortal.Audit;
using CubaCorpPortal.Tests.Fakes;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>
/// CLS-035 AuditedWriteService against NFR-001: the five audited writes, and the shape of
/// the one audit row a clocking correction carries.
/// </summary>
public class AuditedWriteServiceTests
{
    private static AuditEntry Entry(AuditedType type, AuditAction action, string? reason = null, string? previous = null)
        => new()
        {
            AuditedType = type,
            AuditedId = type == AuditedType.Category ? "m.torres" : Guid.NewGuid().ToString(),
            Action = action,
            ActorAdUserId = "l.gomez",
            OccurredAtUtc = DateTimeOffset.UtcNow,
            Reason = reason,
            PreviousValue = previous
        };

    [Fact]
    public async Task An_audit_row_is_appended_to_the_store()
    {
        var store = new FakeAuditStore();
        var service = new AuditedWriteService(store);

        var entry = await service.AppendAsync(Entry(AuditedType.News, AuditAction.Publish));

        Assert.Same(entry, Assert.Single(store.Inserted));
        Assert.Equal("l.gomez", entry.ActorAdUserId);
    }

    [Theory]
    [InlineData(AuditedType.News, AuditAction.Publish)]
    [InlineData(AuditedType.News, AuditAction.Edit)]
    [InlineData(AuditedType.News, AuditAction.Unpublish)]
    [InlineData(AuditedType.News, AuditAction.Feature)]
    [InlineData(AuditedType.Category, AuditAction.CategorySet)]
    [InlineData(AuditedType.Category, AuditAction.CategoryCleared)]
    public async Task Each_of_the_non_clocking_audited_writes_is_accepted(AuditedType type, AuditAction action)
    {
        var service = new AuditedWriteService(new FakeAuditStore());

        var entry = await service.AppendAsync(Entry(type, action));

        Assert.Equal(action, entry.Action);
        Assert.Null(entry.Reason);
        Assert.Null(entry.PreviousValue);
    }

    [Fact]
    public async Task A_clocking_correction_carries_who_when_previous_value_and_reason()
    {
        var service = new AuditedWriteService(new FakeAuditStore());

        var entry = await service.AppendAsync(
            Entry(AuditedType.Clocking, AuditAction.Correct, "forgot to clock out", "08:02-"));

        Assert.Equal("08:02-", entry.PreviousValue);
        Assert.Equal("forgot to clock out", entry.Reason);
    }

    [Fact]
    public async Task A_clocking_row_without_a_reason_is_refused()
    {
        var store = new FakeAuditStore();
        var service = new AuditedWriteService(store);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AppendAsync(Entry(AuditedType.Clocking, AuditAction.Correct)));
        Assert.Empty(store.Inserted);
    }

    [Fact]
    public async Task A_previous_value_on_a_news_row_is_refused()
    {
        var service = new AuditedWriteService(new FakeAuditStore());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AppendAsync(Entry(AuditedType.News, AuditAction.Unpublish, previous: "old")));
    }

    [Fact]
    public async Task An_action_outside_its_audited_type_is_refused()
    {
        var service = new AuditedWriteService(new FakeAuditStore());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AppendAsync(Entry(AuditedType.News, AuditAction.CategorySet)));
    }

    [Fact]
    public async Task A_row_with_no_actor_is_refused()
    {
        var service = new AuditedWriteService(new FakeAuditStore());
        var entry = Entry(AuditedType.News, AuditAction.Publish) with { ActorAdUserId = "  " };

        await Assert.ThrowsAsync<ArgumentException>(() => service.AppendAsync(entry));
    }
}
