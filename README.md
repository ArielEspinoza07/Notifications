# ArielEspinoza.Notifications

[![CI](https://github.com/ArielEspinoza07/Notifications/actions/workflows/ci.yml/badge.svg)](https://github.com/ArielEspinoza07/Notifications/actions/workflows/ci.yml)
[![NuGet Version](https://img.shields.io/nuget/v/ArielEspinoza.Notifications)](https://www.nuget.org/packages/ArielEspinoza.Notifications)
[![NuGet Downloads](https://img.shields.io/nuget/dt/ArielEspinoza.Notifications)](https://www.nuget.org/packages/ArielEspinoza.Notifications)
[![License](https://img.shields.io/github/license/ArielEspinoza07/Notifications)](https://github.com/ArielEspinoza07/Notifications/blob/main/LICENSE)

A decoupled, extensible multichannel notification ecosystem for **.NET 10** inspired by Laravel Notifications. Built with Clean Architecture and Domain-Driven Design (DDD) principles, featuring structured error handling via [`ArielEspinoza.Results`](https://github.com/ArielEspinoza07/Results), XSS-safe HTML templating, real-time SignalR routing, and Entity Framework Core persistence.

## Available Packages

| Package | Description | Recommended Layer |
| :--- | :--- | :--- |
| **`ArielEspinoza.Notifications.Abstractions`** | Core contracts (`INotifiable`, `INotification`, `INotificationChannel`), payloads, `EmailAddress`, and fluent message/template builders with zero infrastructure dependencies. | Domain / Application |
| **`ArielEspinoza.Notifications`** | Parallel `INotificationDispatcher` implementation with aggregated `Result` error handling and DI extensions. | Application / Infrastructure |
| **`ArielEspinoza.Notifications.MailKit`** | SMTP email channel powered by MailKit (`IMailKitSender`). | Infrastructure |
| **`ArielEspinoza.Notifications.EntityFrameworkCore`** | Database persistence channel (`INotificationStore`, `NotificationRecord`) using EF Core. | Infrastructure / Persistence |
| **`ArielEspinoza.Notifications.SignalR`** | Real-time broadcast channel powered by ASP.NET Core SignalR and discriminated targets (`BroadcastTarget`). | Presentation / Web API |

## Installation

Install the abstractions package in your **Domain / Application** layer:

```bash
dotnet add package ArielEspinoza.Notifications.Abstractions
```

Install the core dispatcher and the channel providers you need in your **Infrastructure / Presentation** layer:

```bash
dotnet add package ArielEspinoza.Notifications
dotnet add package ArielEspinoza.Notifications.MailKit
dotnet add package ArielEspinoza.Notifications.EntityFrameworkCore
dotnet add package ArielEspinoza.Notifications.SignalR
```

---

## Package Usage & Code Examples

### 1. `ArielEspinoza.Notifications.Abstractions`

#### Define a Notifiable Entity
Implement `INotifiable` (or `IMailNotifiable` if the entity can receive emails) on your domain entity:

```csharp
using ArielEspinoza.Notifications.Abstractions;

public sealed class Customer : IMailNotifiable
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public IEmail Email { get; init; }

    public Customer(Guid id, string fullName, string email)
    {
        Id = id;
        FullName = fullName;
        Email = new EmailAddress(email); // Implicit conversion from string is also supported
    }
}
```

#### Create a Multichannel Notification
A single notification class can target multiple channels simultaneously by implementing `IMailNotification`, `IDatabaseNotification`, and/or `IBroadcastNotification`:

```csharp
using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

public sealed record OrderShippedNotification(Guid OrderId, string TrackingNumber)
    : IMailNotification, IDatabaseNotification, IBroadcastNotification
{
    public Result<IMailNotificationPayload> ToMail(IMailNotifiable recipient)
    {
        return EmailMessage.ToRecipient(recipient.Email)
            .WithSubject(\$"Order #{OrderId} has shipped!")
            .WithRawTemplate(
                "<h1>Hello {{CustomerName}}</h1><p>Tracking: <strong>{{Tracking}}</strong></p>",
                tpl => tpl
                    .WithVariable("CustomerName", "Jane Doe") // Automatically HTML-encoded (XSS-safe)
                    .WithVariable("Tracking", TrackingNumber))
            .Build();
    }

    public IDatabaseNotificationPayload ToDatabase(INotifiable recipient)
    {
        return new DatabaseNotificationPayload(
            Kind: "OrderShipped",
            Data: new { OrderId, TrackingNumber });
    }

    public IEnumerable<BroadcastTarget> BroadcastOn(INotifiable recipient)
    {
        return
        [
            new BroadcastTarget.User(recipient.Id),
            new BroadcastTarget.Group("shipping-monitors")
        ];
    }

    public IBroadcastNotificationPayload ToBroadcast(INotifiable recipient)
    {
        return new BroadcastNotificationPayload(
            Title: "Order Shipped",
            Body: \$"Order #{OrderId} is on its way ({TrackingNumber}).");
    }
}
```

#### File-Based HTML Templates (`EmailTemplateBuilder`)
You can load `.html` files from disk and safely inject both escaped variables and trusted HTML fragments:

```csharp
var result = EmailMessage.ToRecipient((EmailAddress)"customer@example.com")
    .WithSubject("Monthly Statement")
    .WithTemplate("Templates/statement.html", tpl => tpl
        .WithVariable("UserName", userInputName)          // Escaped via WebUtility.HtmlEncode
        .WithRawHtml("ItemsTable", renderedHtmlTable))    // Injected as raw HTML
    .AddCc((EmailAddress)"audit@example.com")
    .Build();
```

---

### 2. `ArielEspinoza.Notifications` (Core Dispatcher)

Inject `INotificationDispatcher` into your application services or endpoints. All registered channels run concurrently via `Task.WhenAll`. If one or more channels fail, `SendAsync` returns a failed `Result` containing either a single `Error` or an aggregated `ValidationError` without aborting healthy channels:

```csharp
using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

public sealed class OrderService(INotificationDispatcher dispatcher)
{
    public async Task<Result> ShipOrderAsync(Customer customer, Guid orderId, string tracking, CancellationToken ct)
    {
        var notification = new OrderShippedNotification(orderId, tracking);

        Result dispatchResult = await dispatcher.SendAsync(customer, notification, ct);

        if (dispatchResult.IsFailure)
        {
            // Handle single Error or aggregated ValidationError from ArielEspinoza.Results
            return dispatchResult.Error;
        }

        return Result.Success();
    }
}
```

---

### 3. `ArielEspinoza.Notifications.MailKit`

Register the MailKit SMTP channel in `Program.cs`:

```csharp
using ArielEspinoza.Notifications;
using ArielEspinoza.Notifications.MailKit;
using MailKit.Security;

builder.Services
    .AddNotifications()
    .AddMailKit(options =>
    {
        options.Host = "https://example.com";
        options.Port = 587;
        options.SecureSocketOptions = SecureSocketOptions.StartTls;
        options.Username = "noreply@example.com";
        options.Password = "your-smtp-password";
        options.FromName = "My App";
        options.FromAddress = "noreply@example.com";
    });
```

---

### 4. `ArielEspinoza.Notifications.EntityFrameworkCore`

#### Configure your `DbContext`
Add `DbSet<NotificationRecord>` and apply the entity configuration in `OnModelCreating`:

```csharp
using ArielEspinoza.Notifications.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<NotificationRecord> Notifications => Set<NotificationRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyNotificationsConfiguration(tableName: "Notifications");
    }
}
```

#### Register the EF Core Channel
```csharp
using ArielEspinoza.Notifications;
using ArielEspinoza.Notifications.EntityFrameworkCore;

builder.Services
    .AddNotifications()
    .AddEntityFrameworkCore<AppDbContext>(options =>
    {
        options.AutoSaveChanges = true; // Set to false if using an external Unit of Work
    });
```

---

### 5. `ArielEspinoza.Notifications.SignalR`

#### Define your SignalR Hub and Register the Channel
```csharp
using ArielEspinoza.Notifications;
using ArielEspinoza.Notifications.SignalR;
using Microsoft.AspNetCore.SignalR;

public sealed class NotificationHub : Hub;

// In Program.cs:
builder.Services.AddSignalR();

builder.Services
    .AddNotifications()
    .AddSignalR<NotificationHub>(options =>
    {
        options.ClientMethodName = "ReceiveNotification";
    });

var app = builder.Build();
app.MapHub<NotificationHub>("/hubs/notifications");
```

#### Supported `BroadcastTarget` Routes
* `new BroadcastTarget.User(Guid userId)` -> `Clients.User(userId.ToString())`
* `new BroadcastTarget.Group(string name)` -> `Clients.Group(name)`
* `new BroadcastTarget.Connection(string connectionId)` -> `Clients.Client(connectionId)`
* `new BroadcastTarget.All()` -> `Clients.All`

---

## Creating a Custom Channel

Extend the ecosystem with your own channel (e.g., SMS, Push, Slack) by implementing `INotificationChannel<TNotification>` or `INotificationChannel<TNotification, TRecipient>`:

```csharp
using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

public interface ISmsNotification : INotification
{
    string ToSms(INotifiable recipient);
}

public sealed class TwilioSmsChannel : INotificationChannel<ISmsNotification>
{
    public string Name => "TwilioSms";

    public async Task<Result> SendAsync(INotifiable recipient, ISmsNotification notification, CancellationToken ct = default)
    {
        var message = notification.ToSms(recipient);
        // Send SMS via Twilio SDK...
        return Result.Success();
    }
}

// Register in Program.cs:
builder.Services
    .AddNotifications()
    .AddChannel<TwilioSmsChannel>();
```

## License

This project is licensed under the MIT License. See the [LICENSE](https://github.com/ArielEspinoza07/Notifications/blob/main/LICENSE) file for details.