using Microsoft.EntityFrameworkCore;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

/// <summary>Maps <see cref="NotificationRecord"/> in a <c>DbContext</c> model.</summary>
public static class ModelBuilderExtensions
{
    /// <summary>Applies <see cref="NotificationRecordConfiguration"/>; call it from <c>OnModelCreating</c>.</summary>
    /// <param name="modelBuilder">The model builder.</param>
    /// <param name="tableName">The table name.</param>
    /// <param name="schema">The schema; the default schema when <see langword="null"/>.</param>
    /// <returns>The same <paramref name="modelBuilder"/>, for chaining.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="modelBuilder"/> is <see langword="null"/>.</exception>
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