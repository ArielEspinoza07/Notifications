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
| **`ArielEspinoza.Notifications`** | `INotificationDispatcher` implementation that sends through every channel, with aggregated `Result` error handling and DI extensions, and the SMS channel for the SMS provider you choose (`ISmsSender`). | Application / Infrastructure |
| **`ArielEspinoza.Notifications.MailKit`** | SMTP email channel powered by MailKit (`IMailKitSender`). | Infrastructure |
| **`ArielEspinoza.Notifications.EntityFrameworkCore`** | Database persistence channel (`INotificationStore`, `NotificationRecord`) and inbox (`INotificationInbox`) using EF Core. | Infrastructure / Persistence |
| **`ArielEspinoza.Notifications.SignalR`** | Real-time broadcast channel powered by ASP.NET Core SignalR and discriminated targets (`BroadcastTarget`). | Presentation / Web API |
| **`ArielEspinoza.Notifications.Slack`** | Slack channel that posts messages through the Slack Web API (`chat.postMessage`) with a bot token. | Infrastructure |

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
dotnet add package ArielEspinoza.Notifications.Slack
```

---

## Package Usage & Code Examples

### 1. `ArielEspinoza.Notifications.Abstractions`

#### Define a Notifiable Entity
Implement `INotifiable<TKey>` on your domain entity, or `IMailNotifiable<TKey>` if it can receive emails. `TKey` is the type of the entity's own key, so the entity keeps its key and declares nothing else:

| Key | Identifier used by the channels |
| :--- | :--- |
| `Guid` | `GuidNotifiableIdentifier` |
| `int` / `long` | `IntNotifiableIdentifier` / `LongNotifiableIdentifier` |
| `string` (e.g. ASP.NET Core Identity) | `StringNotifiableIdentifier` |
| A strongly typed id implementing `INotifiableIdentifier` | The id itself |

Other key types throw `NotSupportedException`: implement `INotifiableIdentifier` on the key, or implement `INotifiable.Id` yourself. The identifier `Value` is the text stored with database notifications and used as the SignalR user id, so for SignalR user targets it must match the user id SignalR resolves for the connection (by default the `NameIdentifier` claim).

```csharp
using ArielEspinoza.Notifications.Abstractions;

public sealed class Customer : IMailNotifiable<Guid>
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public IEmail Email { get; init; }

    public Customer(Guid id, string fullName, string email)
    {
        Id = id;
        FullName = fullName;
        Email = new EmailAddress(email); // Throws ArgumentException if it is not a valid address
    }
}
```

Each recipient capability has a generic variant for entities: `IMailNotifiable<TKey>` (an `Email`), `ISmsNotifiable<TKey>` (a `Phone`) and `ISlackNotifiable<TKey>` (a `SlackChannel`). An entity implements every capability it has with the same key, and all of them share one `Id`:

```csharp
public sealed class Team : IMailNotifiable<Guid>, ISmsNotifiable<Guid>, ISlackNotifiable<Guid>
{
    public required Guid Id { get; init; }
    public required IEmail Email { get; init; }
    public required IPhoneNumber Phone { get; init; } // new PhoneNumber("+14155550100"): E.164, throws if invalid
    public required string SlackChannel { get; init; } // "#team-sales" or a channel ID such as "C0123456789"
}
```

The non-generic interfaces (`INotifiable`, `IMailNotifiable`, `ISmsNotifiable`, `ISlackNotifiable`) are what channels receive. Implement them directly only when the recipient has no key of its own, which is what `MailRoute`, `SmsRoute` and `SlackRoute` do (see [On-Demand Recipients](#on-demand-recipients)): their `Id`, such as `mail:sales@example.com`, only identifies the send in logs and error messages.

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
            .WithSubject($"Order #{OrderId} has shipped!")
            .WithHtmlTemplate(
                "<h1>Hello {{CustomerName}}</h1><p>Tracking: <strong>{{Tracking}}</strong></p>",
                tpl => tpl
                    .WithVariable("CustomerName", "Jane Doe") // Automatically HTML-encoded (XSS-safe)
                    .WithVariable("Tracking", TrackingNumber))
            .Build();
    }

    public Result<IDatabaseNotificationPayload> ToDatabase(INotifiable recipient)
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

    public Result<IBroadcastNotificationPayload> ToBroadcast(INotifiable recipient)
    {
        return new BroadcastNotificationPayload(
            Title: "Order Shipped",
            Body: $"Order #{OrderId} is on its way ({TrackingNumber}).");
    }
}
```

Every `To{Channel}` method (`ToMail`, `ToDatabase`, `ToBroadcast`, `ToSlack`) returns a `Result`: return the payload, which converts implicitly, or an `Error` when it cannot be built, such as `Error.Validation("Order.MissingTracking", "...")`. The channel then returns that error without sending, and the other channels still run. `BroadcastOn` returns the targets only: an empty list skips the broadcast.

#### HTML Templates (`EmailTemplateBuilder`)
`WithHtmlTemplate` takes the template HTML, not a file path, and safely injects both escaped variables and trusted HTML fragments. `ToMail` runs once per recipient, so load the template once (at startup, from an embedded resource or a cache) instead of reading the file for every email:

```csharp
// Once, e.g. at startup
var statementTemplate = await File.ReadAllTextAsync("Templates/statement.html");

// For each email
var result = EmailMessage.ToRecipient(new EmailAddress("customer@example.com"))
    .WithSubject("Monthly Statement")
    .WithHtmlTemplate(statementTemplate, tpl => tpl
        .WithVariable("UserName", userInputName)          // Escaped via WebUtility.HtmlEncode
        .WithRawHtml("ItemsTable", renderedHtmlTable))    // Injected as raw HTML
    .WithTextBody($"Hello {userInputName}, your statement is ready.") // Plain-text alternative
    .AddCc(new EmailAddress("audit@example.com"))
    .AddReplyTo(new EmailAddress("billing@example.com")) // Replies go to billing, not the sender
    .Build();
```

`WithTextBody` adds a plain-text alternative for clients that do not render HTML; spam filters tend to favor emails that include one. `AddReplyTo` sends replies to another mailbox instead of the sender.

---

### 2. `ArielEspinoza.Notifications` (Core Dispatcher)

Inject `INotificationDispatcher` into your application services or endpoints. A failing channel does not stop the others, and `SendAsync` reports the failures in its `Result`:

- The channels of a recipient run concurrently. With several recipients, recipients are sent one at a time, because channels may share scoped services, such as a `DbContext`, that do not support concurrent use.
- If every failure is a validation error, they are aggregated into a `ValidationError`. Otherwise the first failure that is not a validation error is returned, so an SMTP outage is not reported as a validation error.
- An exception thrown by a channel becomes a `Notifications.{Channel}.UnhandledException` failure. Cancellation is not a failure: `OperationCanceledException` propagates.
- Exceptions are logged through `ILogger` when logging is registered, as in any ASP.NET Core or hosted app. Error messages never include exception messages, which may expose connection strings, hosts or SQL to API clients.
- Each channel is registered once: calling `AddMailKit`, `AddSignalR`, `AddEntityFrameworkCore`, `AddSlack`, `AddSms` or `AddChannel` again does not duplicate it.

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
            // A single error, or a ValidationError when every failure was a validation error
            return dispatchResult.Error;
        }

        return Result.Success();
    }
}
```

#### On-Demand Recipients

To notify an address that is not an entity of your app, such as a sales mailbox or the address typed in a contact form, send to a `MailRoute`:

```csharp
await dispatcher.SendAsync(new MailRoute(new EmailAddress("sales@example.com")), new NewLeadNotification(lead), ct);
```

The same works for Slack with a `SlackRoute`, such as an alerts channel, and for SMS with an `SmsRoute`, such as the number typed in a sign-up form:

```csharp
await dispatcher.SendAsync(new SlackRoute("#alerts"), new NewLeadNotification(lead), ct);
await dispatcher.SendAsync(new SmsRoute(new PhoneNumber("+14155550100")), new VerificationCodeNotification(code), ct);
```

A route implements `IOnDemandNotifiable`. Channels that keep state per recipient skip it: the database channel does not store a notification for an address, and the SignalR channel does not broadcast to it. So a notification that also implements `IDatabaseNotification` only sends the email, the SMS or the Slack message. If you write a custom channel, check for `IOnDemandNotifiable` and decide whether it applies.

#### SMS (`AddSms`)

SMS providers (Twilio, Vonage, Amazon SNS, Azure Communication Services) have different APIs and settings, so the package does not choose one: it provides the channel, and you implement `ISmsSender` for your provider. The sender reads its own options; there are no package SMS settings.

A notification implements `ISmsNotification`, and a recipient `ISmsNotifiable<TKey>` (see [Define a Notifiable Entity](#define-a-notifiable-entity)):

```csharp
using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

public sealed record VerificationCodeNotification(string Code) : ISmsNotification
{
    public Result<SmsMessage> ToSms(ISmsNotifiable recipient) =>
        new SmsMessage($"Your verification code is {Code}");
}
```

`SmsMessage` throws `ArgumentException` for an empty text. Providers split long texts into several billed segments: 160 characters each, or 70 when the text has characters outside the GSM-7 alphabet, such as emoji.

A sender for Twilio, with its options bound from `appsettings.json` and validated when the app starts:

```csharp
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text;
using ArielEspinoza.Notifications;
using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;
using Microsoft.Extensions.Options;

public sealed class TwilioOptions
{
    public const string SectionName = "Twilio";

    [Required] public string AccountSid { get; set; } = string.Empty;
    [Required] public string AuthToken { get; set; } = string.Empty;
    [Required] public string FromNumber { get; set; } = string.Empty;
}

public sealed class TwilioSmsSender(HttpClient http, IOptions<TwilioOptions> options) : ISmsSender
{
    public async Task<Result> SendAsync(IPhoneNumber phone, SmsMessage message, CancellationToken ct = default)
    {
        var twilio = options.Value;
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"https://api.twilio.com/2010-04-01/Accounts/{twilio.AccountSid}/Messages.json")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["To"] = phone.Value,
                ["From"] = twilio.FromNumber,
                ["Body"] = message.Text,
            }),
        };
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Basic",
            Convert.ToBase64String(Encoding.ASCII.GetBytes($"{twilio.AccountSid}:{twilio.AuthToken}")));

        try
        {
            using var response = await http.SendAsync(request, ct);

            return response.IsSuccessStatusCode
                ? Result.Success()
                : Error.Failure("Sms.Twilio.Rejected", $"Twilio responded with HTTP {(int)response.StatusCode}.");
        }
        catch (HttpRequestException)
        {
            return Error.Failure("Sms.Twilio.Unreachable", "Twilio could not be reached.");
        }
    }
}

// In Program.cs:
builder.Services.AddOptions<TwilioOptions>()
    .BindConfiguration(TwilioOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddHttpClient<ISmsSender, TwilioSmsSender>();

builder.Services
    .AddNotifications()
    .AddSms<TwilioSmsSender>();
```

`AddSms<TSender>()` registers the sender as scoped, unless one is already registered: here `AddHttpClient` registers it as a typed client, and that registration is kept. Return a failure from the sender instead of throwing: an exception becomes a `Notifications.Sms.UnhandledException` failure.

The channel returns the error of `ToSms`, the sender failure, or `Notifications.Sms.MissingPhone`, a validation error when the recipient has no phone, such as a customer saved without one; nothing is sent.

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
        options.Host = "smtp.example.com";
        options.Port = 587;
        options.SecureSocketOptions = SecureSocketOptions.StartTls;
        options.Username = "noreply@example.com";
        options.Password = "your-smtp-password";
        options.FromName = "My App";
        options.FromAddress = "noreply@example.com";
    });
```

The options are validated when the app starts: a missing `Host`, an invalid `FromAddress` or a port outside 1-65535 stops the app with an `OptionsValidationException` instead of failing on the first email.

The sender is scoped and keeps one SMTP connection per scope (an HTTP request, a background job): sending to many recipients authenticates once instead of once per email. If the server closed an idle connection, it reconnects once; the connection is closed when the scope is disposed.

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

With `AutoSaveChanges = true`, a record that fails to save is detached from your `DbContext`, so your next `SaveChanges` does not try to insert it again. With `false`, the record is only added to the context and saved by your own `SaveChanges`.

#### Read and Mark Notifications (`INotificationInbox`)
`AddEntityFrameworkCore` also registers an implementation of `INotificationInbox`. The interface lives in `Abstractions`, so your application layer can use it without depending on EF Core. It lists a recipient's notifications, counts the unread ones and marks them as read. Every operation takes the recipient's identifier and is scoped to it, so a user cannot read or mark someone else's notifications.

You pass the identifier, not the entity, so you don't need to load the user just to read their notifications. Build the identifier from the user's claims. It must be the same identifier the entity exposes: for `Customer : IMailNotifiable<Guid>`, that is a `GuidNotifiableIdentifier`.

Every operation returns a `Result`:
- A storage failure becomes a `Notifications.Database.InboxFailed` failure (500). The exception is logged, and the error message does not include it.
- `MarkAsReadAsync` returns `Notifications.Database.NotFound` (404) when the notification does not exist or belongs to another recipient.

The example maps failures with `ToProblemDetails` from [`ArielEspinoza.Results.AspNetCore`](https://www.nuget.org/packages/ArielEspinoza.Results.AspNetCore):

```csharp
using System.Security.Claims;
using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results.AspNetCore;

var notifications = app.MapGroup("/notifications").RequireAuthorization();

notifications.MapGet("/", async (ClaimsPrincipal user, INotificationInbox inbox, bool? unreadOnly, CancellationToken ct) =>
    (await inbox.GetAsync(RecipientId(user), unreadOnly ?? false, take: 20, ct)) // Most recent first
        .Match(TypedResults.Ok, failure => failure.ToProblemDetails()));

notifications.MapGet("/unread-count", async (ClaimsPrincipal user, INotificationInbox inbox, CancellationToken ct) =>
    (await inbox.CountUnreadAsync(RecipientId(user), ct))
        .Match(TypedResults.Ok, failure => failure.ToProblemDetails()));

notifications.MapPost("/{id:guid}/read", async (Guid id, ClaimsPrincipal user, INotificationInbox inbox, CancellationToken ct) =>
    (await inbox.MarkAsReadAsync(RecipientId(user), id, ct))
        .Match(TypedResults.NoContent, failure => failure.ToProblemDetails()));

notifications.MapPost("/read-all", async (ClaimsPrincipal user, INotificationInbox inbox, CancellationToken ct) =>
    (await inbox.MarkAllAsReadAsync(RecipientId(user), ct)) // A single UPDATE statement
        .Match(TypedResults.Ok, failure => failure.ToProblemDetails()));

static GuidNotifiableIdentifier RecipientId(ClaimsPrincipal user) =>
    new(Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!));
```

`StoredNotification` is a read-only copy, and `GetData<T>()` deserializes its data. If you changed `JsonSerializerOptions`, pass the same options: `GetData<T>(options)`.

```csharp
var result = await inbox.GetAsync(recipientId, unreadOnly: true, ct: ct);
if (result.IsFailure)
    return result.Error;

foreach (var notification in result.Value)
{
    if (notification.Kind == "OrderShipped")
    {
        var data = notification.GetData<OrderShippedData>();
    }
}
```

The inbox reads without tracking and updates with `ExecuteUpdate`, so your `DbContext` is left as it was. SQLite cannot sort `DateTimeOffset` columns: on SQLite, add `configurationBuilder.Properties<DateTimeOffset>().HaveConversion<DateTimeOffsetToBinaryConverter>()` to your context's `ConfigureConventions`.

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
* `new BroadcastTarget.User(INotifiableIdentifier userId)` -> `Clients.User(userId.Value)`
* `new BroadcastTarget.Group(string name)` -> `Clients.Group(name)`
* `new BroadcastTarget.Connection(string connectionId)` -> `Clients.Client(connectionId)`
* `new BroadcastTarget.All()` -> `Clients.All`

---

### 6. `ArielEspinoza.Notifications.Slack`

Create a Slack app with the `chat:write` scope, install it in your workspace and invite the bot to the channels it posts to. Then register the channel in `Program.cs`:

```csharp
using ArielEspinoza.Notifications;
using ArielEspinoza.Notifications.Slack;

builder.Services
    .AddNotifications()
    .AddSlack(options => options.BotToken = builder.Configuration["Slack:BotToken"]!);
```

A missing `BotToken` stops the app when it starts with an `OptionsValidationException`. Keep the token in user secrets or a secret store, not in `appsettings.json`.

#### Send a Slack Message

A recipient implements `ISlackNotifiable<TKey>` (the channel it is posted to), and a notification implements `ISlackNotification`:

```csharp
using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

public sealed class Team : ISlackNotifiable<Guid>
{
    public required Guid Id { get; init; }
    public required string SlackChannel { get; init; } // "#team-sales" or a channel ID such as "C0123456789"
}

public sealed record NewLeadNotification(Lead Lead) : ISlackNotification
{
    public Result<SlackMessage> ToSlack(ISlackNotifiable recipient) =>
        new SlackMessage($"New lead: {Lead.Name} ({Lead.Email})");
}
```

To post to a channel that is not an entity of your app, send to a `SlackRoute` (see [On-Demand Recipients](#on-demand-recipients)). A notification can also choose the channel itself with `new SlackMessage(text) { Channel = "#alerts" }`, which takes precedence over the recipient's channel. `SlackMessage` throws `ArgumentException` for an empty text or channel, a bug in the notification; when the text comes from external data, check it in `ToSlack` and return an `Error.Validation` instead.

The channel returns:

- `Notifications.Slack.EmptyChannel`: a validation error when neither the message nor the recipient has a channel, such as a `Team` saved without one; nothing is sent.
- `Notifications.Slack.RateLimited`: Slack throttled the app (HTTP 429); the message says when to retry.
- `Notifications.Slack.SendFailed`: Slack rejected the message (its error code, such as `channel_not_found` or `not_in_channel`, is in the message), answered with an HTTP error or could not be reached.

The HTTP client is registered with `IHttpClientFactory`, so you can add resilience to it, such as `Microsoft.Extensions.Http.Resilience`, through `services.ConfigureHttpClientDefaults`.

---

## Sending in the Background

`SendAsync` sends during the request that calls it, so a slow SMTP server slows down that request. The packages do not include a queue, because an in-memory queue loses pending emails on every restart or deploy. Use the job infrastructure your app already has, such as Hangfire, Quartz or a message broker.

Enqueue identifiers, not entities, and load the entities inside the job. The job runs later in its own scope, and entities do not serialize reliably. For example, with Hangfire:

```csharp
using ArielEspinoza.Notifications.Abstractions;

public sealed class SendOrderShippedJob(AppDbContext db, INotificationDispatcher dispatcher)
{
    public async Task RunAsync(Guid customerId, Guid orderId, string tracking, CancellationToken ct)
    {
        var customer = await db.Customers.FindAsync([customerId], ct);
        if (customer is null)
            return; // Deleted since the job was enqueued

        var result = await dispatcher.SendAsync(customer, new OrderShippedNotification(orderId, tracking), ct);
        if (result.IsFailure)
            throw new InvalidOperationException(result.Error.Message); // Marks the job as failed
    }
}

// In the request:
backgroundJobs.Enqueue<SendOrderShippedJob>(job => job.RunAsync(customer.Id, orderId, tracking, CancellationToken.None));
```

When a failed job is retried, it sends through every channel again, including the ones that already succeeded. The customer may get the email twice, or a second database notification. To avoid this, disable automatic retries for these jobs, or split the channels into separate notifications that can each be retried on their own.

---

## Creating a Custom Channel

Extend the ecosystem with your own channel (e.g., push notifications, WhatsApp) by implementing `INotificationChannel<TNotification>`, or `INotificationChannel<TNotification, TRecipient>` when the channel needs something from the recipient, such as the tokens of its devices.

Declare that capability like `IMailNotifiable`: an interface for the channel and a generic one for the entities, so they keep declaring only their key:

```csharp
using ArielEspinoza.Notifications.Abstractions;
using ArielEspinoza.Results;

// The capability: the channel uses IPushNotifiable, entities implement IPushNotifiable<TKey>
public interface IPushNotifiable : INotifiable
{
    IReadOnlyList<string> DeviceTokens { get; }
}

public interface IPushNotifiable<out TKey> : IPushNotifiable, INotifiable<TKey>
    where TKey : notnull;

public sealed record PushMessage(string Title, string Body);

public interface IPushNotification : INotification
{
    Result<PushMessage> ToPush(IPushNotifiable recipient);
}

public sealed class FirebasePushChannel(IPushClient firebase) : INotificationChannel<IPushNotification, IPushNotifiable>
{
    public string Name => "FirebasePush";

    public async Task<Result> SendAsync(IPushNotifiable recipient, IPushNotification notification, CancellationToken ct = default)
    {
        var message = notification.ToPush(recipient);

        return message.IsFailure
            ? message.Error
            : await firebase.SendAsync(recipient.DeviceTokens, message.Value, ct); // Your push client
    }
}

// An entity with both capabilities:
public sealed class Customer : IMailNotifiable<Guid>, IPushNotifiable<Guid> { ... }

// Register in Program.cs:
builder.Services
    .AddNotifications()
    .AddChannel<FirebasePushChannel>();
```

## License

This project is licensed under the MIT License. See the [LICENSE](https://github.com/ArielEspinoza07/Notifications/blob/main/LICENSE) file for details.