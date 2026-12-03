namespace PluginSmokeTest;

using GameHelper.Plugin;
using ImGuiNET;

public sealed class PluginSmokeTestCore : PCore<SmokeSettings>
{
    private int enableCount;

    public override string GetDescription() =>
        "PluginSmokeTest v2: verifies independent plugin updates.";

    public override void OnEnable(bool isGameOpened)
    {
        enableCount++;
        Console.WriteLine($"[PluginSmokeTest v2] Enabled. Count={enableCount}; gameOpen={isGameOpened}");
    }

    public override void OnDisable()
    {
        Console.WriteLine("[PluginSmokeTest v2] Disabled.");
    }

    public override void DrawSettings()
    {
        ImGui.TextUnformatted("PluginSmokeTest v2 — independent update successful!");
        ImGui.Text($"Enable count this instance: {enableCount}");
    }

    public override void DrawUI() { }
    public override void SaveSettings() { }
}

public sealed class SmokeSettings : IPSettings { }
