using System.Windows;
using System.Windows.Controls;
using HydroLink.Sdk;

namespace HydroLink.App;

public partial class MainWindow
{
    private Action? refreshThreadmill;

    private void BuildThreadmill()
    {
        var panel = Page("Threadmill", "Bei stehendem Band bleibt das gewählte Tempo in HydroLink. Start übernimmt die Vorwahl.");
        var connect = new Button { Content = "VRTI verbinden" };
        connect.Click += async (_, _) =>
        {
            try { await EnsureHost(); await host!.SetModuleAsync("threadmill", true); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "VRTI"); }
        };
        panel.Children.Add(connect);
        var status = new TextBlock { Margin = new Thickness(0, 12, 0, 12) };
        var feedback = new TextBlock { TextWrapping = TextWrapping.Wrap };
        panel.Children.Add(status);
        var controls = new StackPanel();
        panel.Children.Add(controls);
        Slider Field(string name, double min, double max, double initial, double step)
        {
            var label = new TextBlock();
            var slider = new Slider { Minimum = min, Maximum = max, Value = initial, TickFrequency = step, IsSnapToTickEnabled = true, Width = 340, HorizontalAlignment = HorizontalAlignment.Left };
            void Update() => label.Text = $"{name} · {slider.Value:0.##}";
            slider.ValueChanged += (_, _) => Update();
            Update(); controls.Children.Add(label); controls.Children.Add(slider);
            return slider;
        }
        var sending = new SemaphoreSlim(1, 1);
        void Button(string caption, string command, Func<object?>? payload = null)
        {
            var button = new Button { Content = caption };
            button.Click += async (_, _) =>
            {
                try
                {
                    var bus = host?.Bus ?? throw new InvalidOperationException("VRTI getrennt.");
                    var value = payload?.Invoke();
                    if (command == "Stop") await sending.WaitAsync();
                    else if (!sending.Wait(0)) { feedback.Text = "Befehl wird gerade gesendet."; return; }
                    try { feedback.Text = await Task.Run(() => Vrti.Execute(bus, command, value)); }
                    finally { sending.Release(); }
                }
                catch (Exception ex) { feedback.Text = ex.Message; }
            };
            controls.Children.Add(button);
        }
        var speed = Field("Solltempo wählen (km/h)", 0.1, 6, 1, 0.1);
        Button("Tempo übernehmen", "SetTargetSpeed", () => speed.Value);
        Button("Start", "Start", () => speed.Value);
        Button("Stopp", "Stop");
        var limit = Field("Tempolimit (km/h)", 0.1, 6, 6, 0.1);
        Button("Limit übernehmen", "SetSpeedLimit", () => limit.Value);
        Button("AutoWalk ein", "ToggleAutoWalk", () => true);
        Button("AutoWalk aus", "ToggleAutoWalk", () => false);
        var multiplier = Field("VR-Tempo · Faktor", 0, 2, 1, 0.05);
        Button("VR-Tempo übernehmen", "SetAutoWalkSpeedMultiplier", () => multiplier.Value);
        var offset = Field("Offset", -1, 1, 0, 0.05);
        Button("Offset übernehmen", "SetAutoWalkSpeedOffset", () => offset.Value);
        var over = Field("Override", 0, 1, 0, 0.05);
        Button("Override übernehmen", "SetAutoWalkSpeedOverride", () => over.Value);
        Button("Override aufheben", "SetAutoWalkSpeedOverride");
        Button("Richtung sperren", "ToggleYawLock", () => true);
        Button("Richtung freigeben", "ToggleYawLock", () => false);
        Button("Richtung zentrieren", "CenterYawLock");
        panel.Children.Insert(2, feedback);
        refreshThreadmill = () =>
        {
            var online = host != null && latest.TryGetValue("provider/VRTI/status", out var link) && link.Value.ToString() == "connected";
            controls.IsEnabled = online;
            status.Text = online ? "VRTI verbunden · Warte auf Laufband" : "VRTI getrennt";
            if (!online || !latest.TryGetValue("vrti/state", out var item)) return;
            var state = item.Value;
            if (!state.GetProperty("connected").GetBoolean()) { status.Text = "VRTI verbunden · Laufband getrennt"; return; }
            double Get(string name) => state.GetProperty(name).GetDouble();
            var motion = state.GetProperty("running").GetBoolean() ? "läuft" : "steht";
            status.Text = $"VRTI verbunden · Band {motion} · Ist {Get("currentSpeed"):0.#} · Soll {Get("targetSpeed"):0.#} · Limit {Get("userSpeedLimit"):0.#} km/h";
        };
        Tabs.Items.Add(new TabItem { Header = "Threadmill", Content = new ScrollViewer { Content = panel } });
    }
}
