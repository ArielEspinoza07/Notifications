using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Notifications.EntityFrameworkCore;
using ArielEspinoza.Results;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.DependencyInjection;

namespace ArielEspinoza.Notifications.EntityFrameworkCore.Tests;

// SQLite in memory: ExecuteUpdate is not supported by the InMemory provider.
public sealed class EfCoreNotificationInboxTests : IAsyncLifetime, IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);

    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly StringNotifiableIdentifier _alice = new("alice");
    private readonly StringNotifiableIdentifier _bob = new("bob");

    private sealed class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder) =>
            modelBuilder.ApplyNotificationsConfiguration();

        // SQLite cannot order by DateTimeOffset; applications on SQLite need the same converter.
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
            configurationBuilder.Properties<DateTimeOffset>().HaveConversion<DateTimeOffsetToBinaryConverter>();
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    public async Task InitializeAsync()
    {
        await _connection.OpenAsync();
        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _connection.Dispose();

    [Fact]
    public async Task GetAsync_ShouldReturnOnlyTheRecipientNotificationsMostRecentFirst()
    {
        var older = await SeedAsync(_alice, "Older", Now.AddHours(-2));
        var newer = await SeedAsync(_alice, "Newer", Now.AddHours(-1), dataJson: """{"orderId":42}""");
        await SeedAsync(_bob, "OfBob", Now);

        var notifications = await CreateInbox().GetAsync(_alice);

        Assert.Equal([newer.Id, older.Id], notifications.Select(n => n.Id));
        Assert.Equal("Newer", notifications[0].Kind);
        Assert.Equal(Now.AddHours(-1), notifications[0].OccurredAt);
        Assert.Equal(42, notifications[0].GetData<OrderData>()?.OrderId);
        Assert.Null(notifications[1].GetData<OrderData>());
    }

    [Fact]
    public async Task GetAsync_WhenUnreadOnly_ShouldSkipReadNotifications()
    {
        var unread = await SeedAsync(_alice, "Unread", Now);
        await SeedAsync(_alice, "Read", Now, readAt: Now);

        var notifications = await CreateInbox().GetAsync(_alice, unreadOnly: true);

        var notification = Assert.Single(notifications);
        Assert.Equal(unread.Id, notification.Id);
        Assert.False(notification.IsRead);
    }

    [Fact]
    public async Task GetAsync_ShouldReturnAtMostTake()
    {
        for (var i = 0; i < 5; i++)
            await SeedAsync(_alice, "Kind", Now.AddMinutes(i));

        var notifications = await CreateInbox().GetAsync(_alice, take: 3);

        Assert.Equal(3, notifications.Count);
        Assert.Equal(Now.AddMinutes(4), notifications[0].OccurredAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetAsync_WhenTakeIsNotPositive_ShouldThrow(int take)
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => CreateInbox().GetAsync(_alice, take: take));
    }

    [Fact]
    public async Task GetAsync_WhenRecipientIdIsNull_ShouldThrow()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateInbox().GetAsync(null!));
    }

    [Fact]
    public async Task GetAsync_WhenRecipientIdHasAnEmptyValue_ShouldThrow()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => CreateInbox().GetAsync(new EmptyIdentifier()));
    }

    [Fact]
    public async Task CountUnreadAsync_ShouldCountOnlyTheRecipientUnreadNotifications()
    {
        await SeedAsync(_alice, "Unread", Now);
        await SeedAsync(_alice, "Unread", Now);
        await SeedAsync(_alice, "Read", Now, readAt: Now);
        await SeedAsync(_bob, "Unread", Now);

        Assert.Equal(2, await CreateInbox().CountUnreadAsync(_alice));
    }

    [Fact]
    public async Task MarkAsReadAsync_ShouldSetTheReadTime()
    {
        var record = await SeedAsync(_alice, "Kind", Now.AddHours(-1));

        var result = await CreateInbox().MarkAsReadAsync(_alice, record.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal(Now, (await FindAsync(record.Id)).ReadAt);
    }

    [Fact]
    public async Task MarkAsReadAsync_WhenAlreadyRead_ShouldSucceedAndKeepTheOriginalReadTime()
    {
        var readAt = Now.AddHours(-1);
        var record = await SeedAsync(_alice, "Kind", Now.AddHours(-2), readAt: readAt);

        var result = await CreateInbox().MarkAsReadAsync(_alice, record.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal(readAt, (await FindAsync(record.Id)).ReadAt);
    }

    [Fact]
    public async Task MarkAsReadAsync_WhenTheNotificationIsOfAnotherRecipient_ShouldReturnNotFoundAndNotMarkIt()
    {
        var record = await SeedAsync(_bob, "Kind", Now);

        var result = await CreateInbox().MarkAsReadAsync(_alice, record.Id);

        Assert.Equal("Notifications.Database.NotFound", result.Error.Code);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
        Assert.Null((await FindAsync(record.Id)).ReadAt);
    }

    [Fact]
    public async Task MarkAsReadAsync_WhenTheNotificationDoesNotExist_ShouldReturnNotFound()
    {
        var result = await CreateInbox().MarkAsReadAsync(_alice, Guid.CreateVersion7());

        Assert.Equal("Notifications.Database.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task MarkAllAsReadAsync_ShouldMarkOnlyTheRecipientUnreadNotifications()
    {
        var readAt = Now.AddHours(-1);
        var unread1 = await SeedAsync(_alice, "Kind", Now.AddHours(-3));
        var unread2 = await SeedAsync(_alice, "Kind", Now.AddHours(-2));
        var alreadyRead = await SeedAsync(_alice, "Kind", Now.AddHours(-2), readAt: readAt);
        var ofBob = await SeedAsync(_bob, "Kind", Now.AddHours(-2));

        var marked = await CreateInbox().MarkAllAsReadAsync(_alice);

        Assert.Equal(2, marked);
        Assert.Equal(Now, (await FindAsync(unread1.Id)).ReadAt);
        Assert.Equal(Now, (await FindAsync(unread2.Id)).ReadAt);
        Assert.Equal(readAt, (await FindAsync(alreadyRead.Id)).ReadAt);
        Assert.Null((await FindAsync(ofBob.Id)).ReadAt);
    }

    [Fact]
    public async Task AddEntityFrameworkCore_ShouldRegisterTheInbox()
    {
        var services = new ServiceCollection();
        services.AddDbContext<TestDbContext>(options => options.UseSqlite(_connection));
        services.AddNotifications().AddEntityFrameworkCore<TestDbContext>();
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        var inbox = scope.ServiceProvider.GetRequiredService<INotificationInbox>();

        Assert.Equal(0, await inbox.CountUnreadAsync(_alice));
    }

    private sealed record OrderData(int OrderId);

    // A custom identifier that does not validate its value, unlike the built-in ones.
    private sealed record EmptyIdentifier : INotifiableIdentifier
    {
        public string Value => " ";
    }

    private TestDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<TestDbContext>().UseSqlite(_connection).Options);

    // Each call gets its own context, as each request of an application would.
    private EfCoreNotificationInbox<TestDbContext> CreateInbox() =>
        new(CreateContext(), new FixedTimeProvider(Now));

    private async Task<NotificationRecord> SeedAsync(
        StringNotifiableIdentifier recipient,
        string kind,
        DateTimeOffset occurredAt,
        DateTimeOffset? readAt = null,
        string? dataJson = null)
    {
        var record = new NotificationRecord
        {
            RecipientId = recipient.Value,
            Kind = kind,
            DataJson = dataJson,
            OccurredAt = occurredAt,
            ReadAt = readAt,
        };

        await using var context = CreateContext();
        context.Add(record);
        await context.SaveChangesAsync();
        return record;
    }

    private async Task<NotificationRecord> FindAsync(Guid id)
    {
        await using var context = CreateContext();
        return await context.Set<NotificationRecord>().SingleAsync(r => r.Id == id);
    }
}