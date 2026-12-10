using System.Text.Json;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

/// <summary>Options of the EF Core notification channel.</summary>
public sealed class EfCoreNotificationOptions
{
    /// <summary>
    /// Whether each notification is saved immediately with <c>SaveChangesAsync</c>. Set to <see langword="false"/> to
    /// only add it to the <c>DbContext</c> and save it with your own unit of work. Defaults to <see langword="true"/>.
    /// </summary>
    public bool AutoSaveChanges { get; set; } = true;

    /// <summary>Serializes the payload data into <see cref="NotificationRecord.DataJson"/>. Defaults to web settings.</summary>
    public JsonSerializerOptions JsonSerializerOptions { get; set; } = new(JsonSerializerDefaults.Web);
}