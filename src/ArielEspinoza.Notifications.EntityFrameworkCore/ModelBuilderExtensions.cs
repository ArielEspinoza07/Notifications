using Microsoft.EntityFrameworkCore;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

public static class ModelBuilderExtensions
{
    public static ModelBuilder ApplyNotificationsConfiguration(
        this ModelBuilder modelBuilder,
        string tableName = "Notifications",
        string? schema = null)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.ApplyConfiguration(new NotificationRecordConfiguration(tableName, schema));

        return modelBuilder;
    }
}