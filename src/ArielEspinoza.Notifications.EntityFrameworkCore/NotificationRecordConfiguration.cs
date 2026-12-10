using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

/// <summary>
/// Maps <see cref="NotificationRecord"/>, with an index on recipient, read time and occurrence time for unread lists.
/// </summary>
/// <param name="tableName">The table name.</param>
/// <param name="schema">The schema; the default schema when <see langword="null"/>.</param>
public sealed class NotificationRecordConfiguration(string tableName = "Notifications", string? schema = null)
    : IEntityTypeConfiguration<NotificationRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<NotificationRecord> builder)
    {
        builder.ToTable(tableName, schema);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RecipientId)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(x => x.Kind)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.DataJson);

        builder.Property(x => x.OccurredAt)
            .IsRequired();

        builder.Property(x => x.ReadAt);

        builder.HasIndex(x => new { x.RecipientId, x.ReadAt, x.OccurredAt });
    }
}