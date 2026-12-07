using System.Text.Json;
using HydroLink.Core;

internal static class VrtiChecks
{
    internal static void Run(Action<bool,string> check)
    {
        var frames = new List<JsonElement>();
        var control = new VrtiControl(frame => frames.Add(JsonSerializer.SerializeToElement(frame)));
        void State(bool running) => control.Observe(JsonSerializer.SerializeToElement(new { connected = true, running, targetSpeed = running ? 2 : 0, userSpeedLimit = 5, deviceSpeedRange = new { min = 0.5, max = 10 } }));
        string Call(string command, object? value = null) => control.Execute(command, JsonSerializer.SerializeToElement(value), "test");
        State(false);
        check(Call("SetTargetSpeed", 2) == "vorgewählt" && frames.Count == 0, "VRTI stillstehende Vorwahl bleibt lokal");
        Call("Start");
        check(frames.Single().GetProperty("payload").GetString() == "2", "VRTI Start nutzt Vorwahl");
        State(true);
        Call("SetTargetSpeed", 3);
        Call("Stop");
        check(frames.Last().GetProperty("payload").GetString() == "0", "VRTI Stopp sendet Null");
        try { Call("SetTargetSpeed", 3); throw new Exception("Tempo während Stopp"); } catch (InvalidOperationException) { }
        State(false);
        try { Call("Start", 6); throw new Exception("Über Benutzerlimit"); } catch (ArgumentException) { }
        try { Call("SetSpeedLimit", 7); throw new Exception("Über 6 km/h"); } catch (ArgumentException) { }
        Call("SetAutoWalkSpeedOverride");
        check(frames.Last().GetProperty("payload").GetString() == "null", "VRTI Override aufheben");
    }
}
