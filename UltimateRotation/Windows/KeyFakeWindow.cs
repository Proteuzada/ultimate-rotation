using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Windowing;

namespace UltimateRotation.Windows;

/// <summary>
/// Shows the hotbar key of the cast automatic rotation just sent.
/// It only draws. It does not inject a key.
/// </summary>
internal sealed class KeyFakeWindow : Window
{
    private readonly GuideController controller;

    public KeyFakeWindow(GuideController controller)
        : base("Keys###UltimateRotationKeyFake")
    {
        this.controller = controller;
        this.ShowCloseButton = false;
        this.RespectCloseHotkey = false;
        this.Flags = ImGuiWindowFlags.NoDecoration
            | ImGuiWindowFlags.NoInputs
            | ImGuiWindowFlags.NoNav
            | ImGuiWindowFlags.AlwaysAutoResize
            | ImGuiWindowFlags.NoFocusOnAppearing
            | ImGuiWindowFlags.NoBringToFrontOnAppearing;
    }

    public override void PreDraw()
    {
        var display = ImGui.GetIO().DisplaySize;
        ImGui.SetNextWindowPos(new Vector2(display.X * 0.5f - 90f, display.Y * 0.72f), ImGuiCond.Always);
        ImGui.SetNextWindowBgAlpha(0.78f);
    }

    public override void Draw()
    {
        var view = this.controller.Snapshot();
        if (!view.KeyFakeVisible)
            return;

        var key = HotbarKeys.Label(view.KeyFakeActionId, view.KeyFakeActionId);
        var headline = string.IsNullOrEmpty(key) ? view.KeyFakeName : key;
        if (string.IsNullOrEmpty(headline))
            headline = "Key";

        ImGui.SetWindowFontScale(2.1f);
        ImGui.Text(headline);
        ImGui.SetWindowFontScale(1f);
        if (!string.IsNullOrEmpty(key))
            ImGui.TextDisabled(view.KeyFakeName);
        else
            ImGui.TextDisabled("Pressed");
    }
}
