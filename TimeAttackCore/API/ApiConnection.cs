using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace TimeAttackCore.API;

internal sealed class ApiConnection : IDisposable
{
    private readonly ClientWebSocket _socket;
    private readonly JsonSerializerOptions serializerOptions = new JsonSerializerOptions
    {
        IncludeFields = true,
        WriteIndented = false,
        Converters = { new JsonStringEnumConverter() },
    };
    private readonly SemaphoreSlim _sendLock = new(1, 1);

    public ApiConnection(ClientWebSocket socket)
    {
        _socket = socket;
    }

    public bool IsOpen => _socket.State == WebSocketState.Open;

    public async Task SendAsync(string message, CancellationToken ct = default)
    {
        if (!IsOpen)
            throw new InvalidOperationException("WebSocket is not open");

        var bytes = Encoding.UTF8.GetBytes(message);

        // ClientWebSocket does not allow concurrent sends
        await _sendLock.WaitAsync(ct);
        try
        {
            await _socket.SendAsync(
                new ArraySegment<byte>(bytes),
                WebSocketMessageType.Text,
                endOfMessage: true,
                ct);
        }
        finally
        {
            _sendLock.Release();
        }
    }

    // Convenience: serialize an object using the same serializer you already use
    public Task SendAsync<T>(T payload, CancellationToken ct = default)
        => SendAsync(GTFO.API.JSON.JsonSerializer.Serialize(payload, serializerOptions), ct);

    public async Task CloseAsync()
    {
        if (_socket.State == WebSocketState.Open)
        {
            await _sendLock.WaitAsync();
            try
            {
                await _socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
            }
            finally { _sendLock.Release(); }
        }
    }

    public void Dispose()
    {
        _sendLock.Dispose();
        _socket.Dispose();
    }
}
