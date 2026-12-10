using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

public sealed class NotificationRecordConfiguration(string tableName = "Notifications", string? schema = null)
    : IEntityTypeConfiguration<NotificationRecord>
{
    public void Configure(EntityTypeBuilder<NotificationRecord> builder)
    {
        builder.ToTable(tableName, schema);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RecipientId)
            .IsRequired();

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