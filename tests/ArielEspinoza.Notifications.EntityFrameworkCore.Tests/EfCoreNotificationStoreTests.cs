using ArielEspinoza.Notifications.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore;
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
            RecipientId = Guid.NewGuid(),
            Kind = "SystemAlert",
            OccurredAt = DateTimeOffset.UtcNow
        };

        var result = await store.SaveASync(record);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, await context.Notifications.CountAsync());
    }
}