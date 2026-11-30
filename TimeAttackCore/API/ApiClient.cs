using DropServer;
using Player;
using SNetwork;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using TimeAttackCore.Data;
using TimeAttackCore.UI;
using static Il2CppSystem.Globalization.CultureInfo;
using static System.Net.WebRequestMethods;

namespace TimeAttackCore.API;

internal class ApiClient
{
    public static ApiConnection ApiInstance = null;
    private static HttpClient client = new();
    private readonly Uri _baseUri;

    public ApiClient(Uri baseUri) => _baseUri = baseUri;

    public static bool GetIsConnected() { return ApiInstance != null && ApiInstance.IsOpen; }

    public static Action OnConnect = () => { };
    public static Action OnDisconnect = () => { };

    private async Task<string> ConnectAsync(
        string username, 
        string password,
        string gameName)
    {
        var request = new ConnectRequest
        {
            username = username,
            password = password,
            game_name = gameName,
            session_type = SessionType.Player,
        };

        string json = GTFO.API.JSON.JsonSerializer.Serialize(request);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var res = await client.PostAsync(new Uri(_baseUri, "/join"), content);

        switch (res.StatusCode)
        {
            case HttpStatusCode.Conflict:
                throw new Exception("Account of the same name is connected already");
            case HttpStatusCode.NotFound:
                throw new Exception("Game not found");
            case HttpStatusCode.Unauthorized:
                throw new Exception("Wrong password");
        }
        if (!res.IsSuccessStatusCode)
            throw new Exception("Connect failed: HTTP " + (int)res.StatusCode);

        var body = await res.Content.ReadAsStringAsync();
        return GTFO.API.JSON.JsonSerializer.Deserialize<ConnectResponse>(body).token;
    }

    private async Task<ApiConnection> OpenSocketAsync(
        string token, 
        Action<string> onMessage, 
        Action onClose, 
        CancellationToken ct = default)
    {
        var builder = new UriBuilder(_baseUri)
        {
            Scheme = _baseUri.Scheme == "https" ? "wss" : "ws",
            Path = "/ws",
            Query = "token=" + Uri.EscapeDataString(token),
        };

        var socket = new ClientWebSocket();
        await socket.ConnectAsync(builder.Uri, ct);

        _ = Task.Run(() => ReceiveLoop(socket, onMessage, onClose, ct), ct);
        OnConnect();
        return new ApiConnection(socket);
    }

    private static async Task ReceiveLoop(
        ClientWebSocket socket, 
        Action<string> onMessage,
        Action onClose, 
        CancellationToken ct)
    {
        var buffer = new byte[8192];
        try
        {
            while (socket.State == WebSocketState.Open && !ct.IsCancellationRequested)
            {
                var sb = new StringBuilder();
                WebSocketReceiveResult result;
                do
                {
                    result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), ct);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
                        return;
                    }
                    sb.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));
                } while (!result.EndOfMessage);

                onMessage(sb.ToString());
            }
        }
        catch (Exception e) { Plugin.L.LogError(e); }
        finally { onClose?.Invoke(); }
    }

    public async Task<ApiConnection> JoinAsync(
        string username, 
        string password,
        string gameName, 
        Action<string> onMessage)
    {
        var token = await ConnectAsync(username, password, gameName);
        ApiInstance = await OpenSocketAsync(token, onMessage, () => {
                OnDisconnect();
                Console.WriteLine("Disconnected.");
            });

        return ApiInstance;
    }

    public async Task<ApiConnection> JoinAsync(
        LoginInformation login,
        Action<string> onMessage)
    {
        var token = await ConnectAsync(login.username, login.password, login.gameName);
        ApiInstance = await OpenSocketAsync(token, onMessage, () => {
            OnDisconnect();
            Console.WriteLine("Disconnected.");
        });

        return ApiInstance;
    }

    public static async Task<long> SyncAsync(int samples = 8)
    {
        long bestRtt = long.MaxValue;
        long bestOffset = 0;

        for (int i = 0; i < samples; i++)
        {
            long t0 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            long server = long.Parse(await client.GetStringAsync("/time"));
            long t1 = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            long rtt = t1 - t0;
            // skip first sample because TLS handshake is incredibly slow
            if (i > 0 && rtt < bestRtt)
            {
                bestRtt = rtt;
                bestOffset = server - (t0 + rtt / 2);
            }
            await Task.Delay(100);
        }

        return bestOffset;
    }
}
