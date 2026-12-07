using System.Text.Json;

namespace HydroLink.Core;

// One instance per connected socket. Disconnect discards all movement intent.
internal sealed class VrtiControl(Action<object> send)
{
    internal static readonly string[] RequiredEvents = ["TreadmillStateUpdated", "StatisticsUpdated", "AutoWalkSpeedUpdated", "AutoWalkSettingsUpdated"];
    private readonly object gate = new();
    private bool connected, running, stopping;
    private double selected = 1, limit, maximum, minimum;

    public void Observe(JsonElement state)
    {
        lock (gate)
        {
            connected = false;
            if (!state.GetProperty("connected").GetBoolean()) { running = false; return; }
            var target = state.GetProperty("targetSpeed").GetDouble();
            running = state.GetProperty("running").GetBoolean() && target > 0;
            limit = state.GetProperty("userSpeedLimit").GetDouble();
            var range = state.GetProperty("deviceSpeedRange");
            maximum = Math.Min(6, range.GetProperty("max").GetDouble());
            minimum = range.GetProperty("min").GetDouble();
            connected = maximum > 0 && minimum >= 0 && minimum <= maximum;
            if (!state.GetProperty("running").GetBoolean() && target == 0) stopping = false;
        }
    }

    public string Execute(string command, JsonElement value, string reference)
    {
        lock (gate)
        {
            object? payload = value;
            double Number(double low, double high)
            {
                if (value.ValueKind != JsonValueKind.Number || !value.TryGetDouble(out var n) || !double.IsFinite(n) || n < low || n > high)
                    throw new ArgumentException($"Wert außerhalb des Bereichs {low} bis {high}.");
                return n;
            }
            switch (command)
            {
                case "Stop":
                    command = "SetTargetSpeed"; payload = 0; stopping = true; break;
                case "Start":
                case "SetTargetSpeed":
                    if (command == "SetTargetSpeed" && Number(0, 6) == 0)
                    { payload = 0; stopping = true; break; }
                    if (!connected || stopping) throw new InvalidOperationException("Warte auf den Laufbandstatus.");
                    var speed = command == "Start" && value.ValueKind == JsonValueKind.Null ? selected : Number(minimum, Math.Min(limit, maximum));
                    if (speed <= 0 || speed < minimum || speed > Math.Min(limit, maximum))
                        throw new ArgumentException("Vorwahl liegt außerhalb des aktuellen Tempolimits.");
                    selected = speed;
                    if (command != "Start" && !running) return "vorgewählt";
                    command = "SetTargetSpeed"; payload = speed; break;
                case "SetSpeedLimit":
                    if (!connected) throw new InvalidOperationException("Laufband getrennt.");
                    payload = Number(minimum, maximum); break;
                case "SetAutoWalkSpeedMultiplier": payload = Number(0, 2); break;
                case "SetAutoWalkSpeedOffset": payload = Number(-1, 1); break;
                case "SetAutoWalkSpeedOverride":
                    if (value.ValueKind != JsonValueKind.Null) payload = Number(0, 1);
                    break;
                case "SetInputMode":
                    if (value.GetString() is not ("VRChatOSC" or "XInput")) throw new ArgumentException("Eingabemodus ungültig.");
                    break;
                case "ToggleAutoWalk": case "ToggleYawLock":
                    if (value.ValueKind != JsonValueKind.Null) payload = value.GetBoolean();
                    break;
                case "EventSubscribe": case "EventUnsubscribe":
                    var events = value.EnumerateArray().Select(e => e.GetString()).ToArray();
                    payload = command == "EventUnsubscribe" ? events.Except(RequiredEvents).ToArray() : events;
                    break;
                case "GetHistoricMonthlyStats": case "GetHistoricDailyStats": case "GetHistoricSessions":
                    if (value.GetProperty("startTime").GetInt64() >= value.GetProperty("endTime").GetInt64())
                        throw new ArgumentException("Zeitbereich ungültig.");
                    break;
                case "GetAutoWalkSettings": case "GetTreadmillState": case "CenterYawLock":
                case "GetStatistics": case "ResetStatistics": break;
                default: throw new ArgumentException("Unbekannter VRTI-Befehl.");
            }
            var frame = new Dictionary<string, object?> { ["command"] = command, ["refId"] = reference };
            if (value.ValueKind != JsonValueKind.Null || command is "SetTargetSpeed" or "SetAutoWalkSpeedOverride")
                frame["payload"] = JsonSerializer.Serialize(payload);
            send(frame);
            return "gesendet";
        }
    }
}
