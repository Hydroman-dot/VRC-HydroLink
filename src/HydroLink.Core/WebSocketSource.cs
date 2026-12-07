using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using HydroLink.Sdk;

namespace HydroLink.Core;

public sealed class WebSocketSource(string name, Uri uri, Settings settings, IDataBus bus, Action<string> log) : Worker(name, ComponentKind.Source, log)
{
    private static Task Send(ClientWebSocket ws, object data, CancellationToken token) => ws.SendAsync(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(data)), WebSocketMessageType.Text, true, token);
    protected override async Task Run(CancellationToken token)
    {
        int failures = 0;
        while (!token.IsCancellationRequested)
        {
            using var ws = new ClientWebSocket();
            ws.Options.KeepAliveInterval = Id == "VRCOSC" ? Timeout.InfiniteTimeSpan : TimeSpan.FromSeconds(20);
            using var connection = CancellationTokenSource.CreateLinkedTokenSource(token);
            VrtiControl? control = null;
            IDisposable? commands = null;
            Task heartbeat = Task.CompletedTask;
            try
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(token); timeout.CancelAfter(TimeSpan.FromSeconds(10));
                await ws.ConnectAsync(uri, timeout.Token);
                Log(Id + " verbunden");
                bus.Publish("provider/" + Id + "/status", "connected", Id);
                if (Id == "VRTI")
                {
                    await Send(ws, new { command = "EventSubscribe", payload = JsonSerializer.Serialize(new[] { "TreadmillStateUpdated", "StatisticsUpdated", "AutoWalkSpeedUpdated", "AutoWalkSettingsUpdated" }) }, token);
                    await Send(ws, new { command = "GetTreadmillState" }, token);
                    await Send(ws, new { command = "GetStatistics" }, token);
                    await Send(ws, new { command = "GetAutoWalkSettings" }, token);
                    control = new VrtiControl(frame =>
                    {
                        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(connection.Token);
                        deadline.CancelAfter(TimeSpan.FromSeconds(2));
                        Send(ws, frame, deadline.Token).GetAwaiter().GetResult();
                    });
                    commands = bus.Subscribe("vrti/command", request =>
                    {
                        var body = request.Value;
                        if (!body.TryGetProperty("refId", out var id) || !Guid.TryParse(id.GetString(), out var reference)) return;
                        var reply = "vrti/result/" + reference;
                        string status;
                        try { status = control.Execute(body.GetProperty("command").GetString()!, body.GetProperty("payload"), reference.ToString()); }
                        catch (Exception ex) { bus.Publish(reply, new { ok = false, message = ex.Message }, Id); return; }
                        bus.Publish(reply, new { ok = true, message = status }, Id);
                    });
                }
                if (Id == "HypeRate")
                {
                    await Send(ws, new { topic = "hr:" + settings.HypeRateId, @event = "phx_join", payload = new { }, @ref = 0 }, token);
                    heartbeat = Heartbeat(ws, connection.Token);
                }
                var buffer = new byte[8192];
                while (!token.IsCancellationRequested && ws.State == WebSocketState.Open)
                {
                    using var message = new MemoryStream();
                    WebSocketReceiveResult result;
                    do
                    {
                        using var receiveTimeout = CancellationTokenSource.CreateLinkedTokenSource(token);
                        if (Id == "Pulsoid") receiveTimeout.CancelAfter(TimeSpan.FromSeconds(90));
                        result = await ws.ReceiveAsync(buffer, receiveTimeout.Token);
                        if (result.MessageType == WebSocketMessageType.Close) { Log(Id + ": Server beendet Verbindung, Code " + (int?)result.CloseStatus); throw new WebSocketException("Connection closed"); }
                        message.Write(buffer, 0, result.Count);
                        if (message.Length > 1024 * 1024) throw new FormatException("Message exceeds 1 MiB");
                    } while (!result.EndOfMessage);
                    if (result.MessageType != WebSocketMessageType.Text) continue;
                    failures = 0;
                    bus.Publish("provider/" + Id + "/status", "connected", Id);
                    try {
                        if (control != null)
                        {
                            using var packet = JsonDocument.Parse(message.ToArray());
                            var root = packet.RootElement;
                            if (root.TryGetProperty("event", out var evt) && evt.GetString() == "TreadmillStateUpdated")
                            {
                                var payload = root.GetProperty("payload");
                                var state = payload.ValueKind == JsonValueKind.String ? JsonSerializer.Deserialize<JsonElement>(payload.GetString()!) : payload;
                                control.Observe(state);
                                bus.Publish("vrti/state", state, Id);
                            }
                        }
                        Telemetry.Parse(Id, Encoding.UTF8.GetString(message.ToArray()), bus, Id == settings.MovementSource || Id == settings.HeartSource, settings.VrtiTimeMilliseconds); }
                    catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException) { Log(Id + ": ungültige Nachricht übersprungen"); }
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { break; }
            catch (Exception ex) { failures = Math.Min(failures + 1, 5); Log(Id + ": getrennt (" + ex.GetType().Name + ") · automatische Wiederverbindung" ); }
            finally { commands?.Dispose(); if (control != null) bus.Publish("vrti/state", new { connected = false }, Id); bus.Publish("provider/" + Id + "/status", "disconnected", Id); await connection.CancelAsync(); try { await heartbeat; } catch (OperationCanceledException) { } catch (WebSocketException) { } }
            await Task.Delay(Id == "Pulsoid" ? Math.Min(30000, 1000 * (1 << failures)) : 3000, token);
        }
    }
    private static async Task Heartbeat(ClientWebSocket ws, CancellationToken token)
    {
        var reference = 1;
        while (!token.IsCancellationRequested)
        {
            await Task.Delay(10000, token);
            await Send(ws, new { topic = "phoenix", @event = "heartbeat", payload = new { }, @ref = reference++ }, token);
        }
    }
}

