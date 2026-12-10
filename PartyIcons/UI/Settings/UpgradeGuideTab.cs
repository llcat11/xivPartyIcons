using Dalamud.Interface.Colors;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Bindings.ImGui;
using PartyIcons.Configuration;
using PartyIcons.Runtime;
using PartyIcons.UI.Utils;
using System.Linq;
using System.Numerics;

namespace PartyIcons.UI.Settings;

public static class UpgradeGuideTab
{
    public static bool ForceRedisplay { get; set; }

    public static void Draw()
    {
        var buttonSize = new Vector2(100f, 80f) * ImGuiHelpers.GlobalScale;

        using (ImRaii.PushColor(ImGuiCol.Text, ImGuiColors.ParsedGreen)) {
            ImGui.TextWrapped("Party Icons 升级指南（适用于 1.2 版本）");
        }

        ImGui.TextWrapped("Party Icons 的 7.0 版本更新改变了状态图标的显示方式。");
        using (ImRaii.PushColor(ImGuiCol.Text, ImGuiColors.DalamudGrey2)) {
            ImGui.TextWrapped("（状态图标是指在线状态的图标，例如离线、观看剧情、等待任务、导师、新冒险者（豆芽）等。）");
        }
        ImGui.TextWrapped("从本版本开始，可以同时显示职业图标和状态图标，并且可以针对每种名牌显示类型单独自定义。");

        ImGuiExt.Spacer(8);
        using (ImRaii.PushColor(ImGuiCol.Text, ImGuiColors.DalamudYellow)) {
            ImGui.TextWrapped("您希望如何显示状态图标？");
        }
        ImGuiExt.Spacer(8);

        if (ImGui.Button("使用新的\n  默认设置", buttonSize)) {
            UseNewDefaults();
        }
        ImGui.SameLine();
        ImGui.TextWrapped("在副本中，某些重要状态会与职业图标交换，其余状态下大多隐藏。在大世界中，大多数状态会显示在各自的状态图标槽位中。");
        ImGui.Separator();

        if (ImGui.Button("复制旧版\n 优先显示\n  系统", buttonSize)) {
            ReplicatePriority();
        }
        ImGui.SameLine();
        ImGui.TextWrapped("某些重要状态图标（例如离线、暂离或观看剧情）会在适当时完全替换职业图标，其他状态下状态图标则隐藏。");
        ImGui.Separator();

        if (ImGui.Button("完全不显示\n 状态图标", buttonSize)) {
            NoIcons();
        }
        ImGui.SameLine();
        ImGui.TextWrapped("仅显示职业图标。");
        ImGui.Separator();

        if (ForceRedisplay) {
            if (ImGui.Button("取消", buttonSize)) {
                Cancel();
            }
            ImGui.SameLine();
            ImGui.TextWrapped("不会进行任何更改。");
            ImGui.Separator();
        }

        ImGui.TextWrapped("请选择上述选项之一以继续。您可以从“整体”选项卡再次打开此窗口，或在“外观”和“状态图标”选项卡中更详细地自定义状态图标可见性。");
    }

    private static void UseNewDefaults()
    {
        foreach (var config in Plugin.Settings.DisplayConfigs.Configs.Where(c => c.Preset != DisplayPreset.Custom)) {
            config.StatusIcon.Show = true;
            config.SwapStyle = StatusSwapStyle.Swap;
            config.StatusSelectors[ZoneType.Overworld] = new StatusSelector(StatusPreset.Overworld);
        }
        Plugin.Settings.SelectorsDialogComplete = true;
        Plugin.Settings.Save();
        ForceRedisplay = false;

    }

    private static void ReplicatePriority()
    {
        foreach (var config in Plugin.Settings.DisplayConfigs.Configs.Where(c => c.Preset != DisplayPreset.Custom)) {
            config.StatusIcon.Show = true;
            config.SwapStyle = StatusSwapStyle.Replace;
            config.StatusSelectors[ZoneType.Overworld] = new StatusSelector(StatusPreset.OverworldLegacy);
        }
        Plugin.Settings.SelectorsDialogComplete = true;
        Plugin.Settings.Save();
        ForceRedisplay = false;
    }

    private static void NoIcons()
    {
        foreach (var config in Plugin.Settings.DisplayConfigs.Configs.Where(c => c.Preset != DisplayPreset.Custom)) {
            config.StatusIcon.Show = false;
        }
        Plugin.Settings.SelectorsDialogComplete = true;
        Plugin.Settings.Save();
        ForceRedisplay = false;
    }

    private static void Cancel()
    {
        ForceRedisplay = false;
    }
}