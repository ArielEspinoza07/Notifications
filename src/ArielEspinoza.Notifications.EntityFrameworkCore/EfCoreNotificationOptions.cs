using System.Text.Json;

namespace ArielEspinoza.Notifications.EntityFrameworkCore;

public sealed class EfCoreNotificationOptions
{
    public bool AutoSaveChanges { get; set; } = true;

    public JsonSerializerOptions JsonSerializerOptions { get; set; } = new(JsonSerializerDefaults.Web);
}