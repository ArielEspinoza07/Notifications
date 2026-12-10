using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ArielEspinoza.Notifications.MailKit.Tests;

// Minimal plain-text SMTP server on loopback that records connections, messages and QUIT commands.
internal sealed class FakeSmtpServer : IAsyncDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly ConcurrentBag<TcpClient> _clients = [];
    private readonly ConcurrentQueue<string> _received = new();
    private readonly CancellationTokenSource _stop = new();
    private readonly Task _acceptLoop;
    private int _connections;
    private int _messages;
    private int _quits;

    public FakeSmtpServer()
    {
        _listener.Start();
        _acceptLoop = AcceptLoopAsync();
    }

    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;
    public int Connections => Volatile.Read(ref _connections);
    public int Messages => Volatile.Read(ref _messages);
    public int Quits => Volatile.Read(ref _quits);

    // The raw MIME of each message received, in order.
    public IReadOnlyList<string> ReceivedMessages => [.. _received];

    public MailKitOptions Options() => new()
    {
        Host = "127.0.0.1",
        Port = Port,
        SecureSocketOptions = global::MailKit.Security.SecureSocketOptions.None,
        FromAddress = "from@test.com",
    };

    // Simulates a server closing idle connections.
    public void DropConnections()
    {
        while (_clients.TryTake(out var client))
            client.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        _listener.Stop();
        DropConnections();
        try { await _acceptLoop; } catch (Exception) { /* listener stopped */ }
        _stop.Dispose();
    }

    private async Task AcceptLoopAsync()
    {
        while (!_stop.IsCancellationRequested)
        {
            var client = await _listener.AcceptTcpClientAsync(_stop.Token);
            Interlocked.Increment(ref _connections);
            _clients.Add(client);
            _ = Task.Run(() => HandleAsync(client));
        }
    }

    private async Task HandleAsync(TcpClient client)
    {
        try
        {
            var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.ASCII);
            await using var writer = new StreamWriter(stream, Encoding.ASCII) { NewLine = "\r\n", AutoFlush = true };

            await writer.WriteLineAsync("220 localhost ESMTP");
            while (await reader.ReadLineAsync() is { } line)
            {
                var command = line.Split(' ', 2)[0].ToUpperInvariant();
                switch (command)
                {
                    case "EHLO" or "HELO":
                        await writer.WriteLineAsync("250 localhost");
                        break;
                    case "DATA":
                        await writer.WriteLineAsync("354 End data with <CR><LF>.<CR><LF>");
                        var mime = new StringBuilder();
                        while (await reader.ReadLineAsync() is { } data && data != ".")
                            mime.AppendLine(data);

                        _received.Enqueue(mime.ToString());
                        Interlocked.Increment(ref _messages);
                        await writer.WriteLineAsync("250 OK");
                        break;
                    case "QUIT":
                        Interlocked.Increment(ref _quits);
                        await writer.WriteLineAsync("221 Bye");
                        return;
                    default:
                        await writer.WriteLineAsync("250 OK");
                        break;
                }
            }
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException)
        {
            // Connection dropped.
        }
    }
}