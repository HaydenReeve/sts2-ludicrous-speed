using System;
using System.Collections.Generic;
using System.Linq;

using Godot;

using HarmonyLib;

using LudicrousSpeed.Core;

using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Screens.Settings;

namespace LudicrousSpeed.Settings;

/// <summary>
///     Adds a Ludicrous Mode row below Fast Mode in the General settings. The row copies the vanilla
///     Screenshake row and runs the game's base <see cref="NPaginator"/> script, which writes no
///     setting of its own.
/// </summary>
internal static class LudicrousModeRow
{
    private const string ROW_NAME = "LudicrousMode";
    private const string DIVIDER_NAME = "LudicrousModeDivider";
    private const string LABEL = "Ludicrous Mode";
    private const string PAGINATOR_SCRIPT = "res://src/Core/Nodes/Screens/Settings/NPaginator.cs";

    private static readonly LudicrousLevel[] levels = Enum.GetValues<LudicrousLevel>();

    private static readonly AccessTools.FieldRef<NPaginator, List<string>> optionsRef
        = AccessTools.FieldRefAccess<NPaginator, List<string>>("_options");

    private static readonly AccessTools.FieldRef<NPaginator, MegaLabel> labelRef
        = AccessTools.FieldRefAccess<NPaginator, MegaLabel>("_label");

    private static readonly AccessTools.FieldRef<NPaginator, int> indexRef
        = AccessTools.FieldRefAccess<NPaginator, int>("_currentIndex");

    private static bool loggedAdded;
    private static bool loggedFailure;

    internal static void Inject(NSettingsScreen screen)
    {
        try
        {
            Node content = screen.GetNode<NSettingsPanel>("%GeneralSettings").Content;

            if (content.HasNode(ROW_NAME))
                return;

            Node fastRow = content.GetNode("FastMode");
            Node shakeRow = content.GetNode("Screenshake");
            Node divider = content.GetNode("CombatSpeedDivider");

            Control row = StripScript<Control>(shakeRow.Duplicate());
            row.Name = ROW_NAME;

            NPaginator? paginator = AttachPaginatorScript(row.GetNode("Paginator"));

            if (paginator is null)
            {
                row.QueueFree();
                LogFailureOnce($"{PAGINATOR_SCRIPT} did not load as an NPaginator");
                return;
            }

            optionsRef(paginator).AddRange(levels.Select(Label));

            Node rowDivider = divider.Duplicate();
            rowDivider.Name = DIVIDER_NAME;

            int below = fastRow.GetIndex() + 1;
            content.AddChild(rowDivider);
            content.MoveChild(rowDivider, below);
            content.AddChild(row);
            content.MoveChild(row, below + 1);

            row.GetNode<MegaRichTextLabel>("Label").Text = LABEL;
            ShowLevel(paginator, SpeedRuntime.ActiveConfig.LudicrousMode);

            if (loggedAdded)
                return;

            loggedAdded = true;
            Log.Info("[LudicrousSpeed] Added the Ludicrous Mode row to the settings screen.");
        }
        catch (Exception ex)
        {
            LogFailureOnce($"{ex.GetType().Name}: {ex.Message}");
        }
    }

    internal static void OnIndexChanged(NPaginator paginator, int index)
    {
        if (!IsOurs(paginator) || index < 0 || index >= levels.Length)
            return;

        string label = Label(levels[index]);
        labelRef(paginator).SetTextAutoSize(label);

        SpeedConfig config = SpeedRuntime.ActiveConfig with { LudicrousMode = levels[index] };
        SpeedRuntime.ActiveConfig = config;
        SettingsStore.Save(config);
        Log.Info($"[LudicrousSpeed] Ludicrous Mode set to {label}.");
    }

    // Vanilla paginators override OnIndexChanged without calling base, so only this row reaches the postfix.
    private static bool IsOurs(NPaginator paginator)
    {
        return paginator.GetParent()?.Name == ROW_NAME;
    }

    private static string Label(LudicrousLevel level)
    {
        return level == LudicrousLevel.Off ? "Off" : $"{(int)level}×";
    }

    private static void ShowLevel(NPaginator paginator, LudicrousLevel level)
    {
        int index = Math.Max(Array.IndexOf(levels, level), 0);
        indexRef(paginator) = index;
        labelRef(paginator).SetTextAutoSize(Label(levels[index]));
    }

    private static NPaginator? AttachPaginatorScript(Node node)
    {
        ulong id = node.GetInstanceId();
        node.SetScript(GD.Load<Script>(PAGINATOR_SCRIPT));
        return GodotObject.InstanceFromId(id) as NPaginator;
    }

    // Setting a script replaces the node's managed wrapper, so the old reference is disposed.
    private static T StripScript<T>(Node node) where T : GodotObject
    {
        ulong id = node.GetInstanceId();
        node.SetScript(new Variant());
        return (T)GodotObject.InstanceFromId(id)!;
    }

    private static void LogFailureOnce(string reason)
    {
        if (loggedFailure)
            return;

        loggedFailure = true;
        Log.Warn($"[LudicrousSpeed] Could not add the Ludicrous Mode settings row ({reason}).");
    }
}
