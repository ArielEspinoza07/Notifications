using ArielEspinoza.Notifications.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Options;

namespace ArielEspinoza.Notifications.EntityFrameworkCore.Tests;

public sealed class EfCoreNotificationStoreTests
{
    private sealed class TestDbContext(DbContextOptions<TestDbContext> options) : DbContext(options)
    {
        public DbSet<NotificationRecord> Notifications => Set<NotificationRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyNotificationsConfiguration();
        }
    }

    [Fact]
    public async Task SaveAsync_WhenAutoSaveIsEnabled_ShouldPersistRecordInDatabase()
    {
        var dbOptions = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new TestDbContext(dbOptions);
        var store = new EfCoreNotificationStore<TestDbContext>(
            context,
            Options.Create(new EfCoreNotificationOptions { AutoSaveChanges = true }));

        var record = new NotificationRecord
        {
            RecipientId = Guid.NewGuid().ToString(),
            Kind = "SystemAlert",
            OccurredAt = DateTimeOffset.UtcNow
        };

        var result = await store.SaveAsync(record);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, await context.Notifications.CountAsync());
    }

    [Fact]
    public async Task SaveAsync_WhenSavingFails_ShouldReturnFailureAndStopTrackingTheRecord()
    {
        await using var context = CreateContext(new FailingSaveInterceptor());
        var logger = new FakeLogger<EfCoreNotificationStore<TestDbContext>>();
        var store = new EfCoreNotificationStore<TestDbContext>(
            context, Options.Create(new EfCoreNotificationOptions()), logger);

        var result = await store.SaveAsync(NewRecord());

        Assert.Equal("Notifications.Database.PersistenceFailed", result.Error.Code);
        Assert.DoesNotContain("database is down", result.Error.Message, StringComparison.Ordinal);
        var log = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal(LogLevel.Error, log.Level);
        Assert.Contains("database is down", log.Exception?.Message, StringComparison.Ordinal);
        // Otherwise the next SaveChanges of the application would try to insert it again.
        Assert.Empty(context.ChangeTracker.Entries<NotificationRecord>());
    }

    [Fact]
    public async Task SaveAsync_WhenCancelled_ShouldThrowAndStopTrackingTheRecord()
    {
        await using var context = CreateContext();
        var store = CreateStore(context);
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => store.SaveAsync(NewRecord(), cts.Token));
        Assert.Empty(context.ChangeTracker.Entries<NotificationRecord>());
    }

    [Fact]
    public async Task SaveAsync_WhenAutoSaveIsDisabled_ShouldOnlyTrackTheRecord()
    {
        await using var context = CreateContext();
        var store = CreateStore(context, autoSaveChanges: false);

        var result = await store.SaveAsync(NewRecord());

        Assert.True(result.IsSuccess);
        Assert.Single(context.ChangeTracker.Entries<NotificationRecord>(), e => e.State == EntityState.Added);
        Assert.Equal(0, await context.Notifications.CountAsync());
    }

    private static TestDbContext CreateContext(params IInterceptor[] interceptors) =>
        new(new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(interceptors)
            .Options);

    private static EfCoreNotificationStore<TestDbContext> CreateStore(TestDbContext context, bool autoSaveChanges = true) =>
        new(context, Options.Create(new EfCoreNotificationOptions { AutoSaveChanges = autoSaveChanges }));

    private static NotificationRecord NewRecord() =>
        new() { RecipientId = Guid.NewGuid().ToString(), Kind = "SystemAlert", OccurredAt = DateTimeOffset.UtcNow };

    private sealed class FailingSaveInterceptor : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
            => throw new InvalidOperationException("The database is down.");
    }
}