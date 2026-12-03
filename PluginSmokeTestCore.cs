namespace PluginSmokeTest;

using GameHelper.Plugin;
using ImGuiNET;

/// <summary>
/// Minimal diagnostic plugin. It only displays a status panel and writes
/// lifecycle messages to the GameHelper console.
/// </summary>
public sealed class PluginSmokeTestCore : PCore<SmokeSettings>
{
    private int enableCount;

    public override string GetDescription() =>
        "Minimal plugin used to verify independent build, loading and reload.";

    public override void OnEnable(bool isGameOpened)
    {
        enableCount++;
        Console.WriteLine($"[PluginSmokeTest] Enabled. Count={enableCount}; gameOpen={isGameOpened}");
    }

    public override void OnDisable()
    {
        Console.WriteLine("[PluginSmokeTest] Disabled.");
    }

    public override void DrawSettings()
    {
        ImGui.TextUnformatted("PluginSmokeTest loaded successfully.");
        ImGui.Text($"Enable count this instance: {enableCount}");
    }

    public override void DrawUI()
    {
        // Intentionally empty: this test does not draw over the game.
    }

    public override void SaveSettings()
    {
        // No persistent settings are needed for this test.
    }
}

public sealed class SmokeSettings : IPSettings
{
}
