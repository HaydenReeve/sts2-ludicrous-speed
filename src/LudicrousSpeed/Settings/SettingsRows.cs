using System;
using System.Collections.Generic;
using System.Linq;

using Godot;

using HarmonyLib;

using LudicrousSpeed.Core;

using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Screens.Settings;

namespace LudicrousSpeed.Settings;

/// <summary>
///     Adds the Ludicrous Mode and Effect Delays rows below Fast Mode in the General settings. Each
///     row copies the vanilla Screenshake row and runs the game's base <see cref="NPaginator"/>
///     script, which doesn't write a setting of its own.
/// </summary>
internal static class SettingsRows
{
    private const string TEXT_TABLE = "settings_ui";
    private const string OFF_KEY = "VSYNC_OFF";
    private const string PAGINATOR_SCRIPT = "res://src/Core/Nodes/Screens/Settings/NPaginator.cs";

    private static readonly LudicrousLevel[] levels = Enum.GetValues<LudicrousLevel>();

    private static readonly Row[] rows =
    [
        new(
            "LudicrousMode",
            SettingsText.NAME_KEY,
            SettingsText.DESCRIPTION_KEY,
            () => [.. levels.Select(level => level == LudicrousLevel.Off ? Text(OFF_KEY) : $"{(int)level}×")],
            config => Array.IndexOf(levels, config.LudicrousMode),
            (config, index) => config with { LudicrousMode = levels[index] }
        ),
        new(
            "EffectDelays",
            SettingsText.DELAYS_NAME_KEY,
            SettingsText.DELAYS_DESCRIPTION_KEY,
            () => [.. SettingsText.DelayKeys.Select(Text)],
            config => (int)config.EffectDelays,
            (config, index) => config with { EffectDelays = (EffectDelays)index }
        ),
    ];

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

            if (content.HasNode(rows[0].Name))
                return;

            // Changing the language replaces the game's tables, so add the text each time a settings screen opens.
            LocManager locale = LocManager.Instance;
            locale.GetTable(TEXT_TABLE).MergeWith(SettingsText.Load(locale.Language));

            int below = content.GetNode("FastMode").GetIndex() + 1;

            foreach (Row row in rows)
            {
                if (!AddRow(content, row, below))
                    return;

                below += 2;
            }

            if (loggedAdded)
                return;

            loggedAdded = true;
            Log.Info("[LudicrousSpeed] Added the Ludicrous Mode and Effect Delays rows to the settings screen.");
        }
        catch (Exception ex)
        {
            LogFailureOnce($"{ex.GetType().Name}: {ex.Message}");
        }
    }

    internal static void OnIndexChanged(NPaginator paginator, int index)
    {
        // Vanilla paginators override OnIndexChanged without calling base, so only the mod's rows reach here.
        Row? row = rows.FirstOrDefault(candidate => paginator.GetParent()?.Name == candidate.Name);

        if (row is null || index < 0 || index >= optionsRef(paginator).Count)
            return;

        labelRef(paginator).SetTextAutoSize(optionsRef(paginator)[index]);

        SpeedConfig config = row.Write(SpeedRuntime.ActiveConfig, index);
        SpeedRuntime.ActiveConfig = config;
        SettingsStore.Save(config);
        Log.Info($"[LudicrousSpeed] Changed settings to {config}.");
    }

    private static bool AddRow(Node content, Row row, int below)
    {
        Control control = StripScript<Control>(content.GetNode("Screenshake").Duplicate());
        control.Name = row.Name;

        NPaginator? paginator = AttachPaginatorScript(control.GetNode("Paginator"));

        if (paginator is null)
        {
            control.QueueFree();
            LogFailureOnce($"{PAGINATOR_SCRIPT} did not load as an NPaginator");
            return false;
        }

        optionsRef(paginator).AddRange(row.Labels());

        Node divider = content.GetNode("CombatSpeedDivider").Duplicate();
        divider.Name = $"{row.Name}Divider";

        content.AddChild(divider);
        content.MoveChild(divider, below);
        content.AddChild(control);
        content.MoveChild(control, below + 1);

        control.GetNode<MegaRichTextLabel>("Label").Text = Text(row.NameKey);
        AddHoverTip(control, row);

        int index = row.Read(SpeedRuntime.ActiveConfig);
        indexRef(paginator) = index;
        labelRef(paginator).SetTextAutoSize(optionsRef(paginator)[index]);
        return true;
    }

    private static string Text(string key)
    {
        return new LocString(TEXT_TABLE, key).GetFormattedText();
    }

    private static void AddHoverTip(Control control, Row row)
    {
        HoverTip tip = new(new LocString(TEXT_TABLE, row.NameKey), new LocString(TEXT_TABLE, row.DescriptionKey));

        control.MouseEntered += () =>
            NHoverTipSet.CreateAndShow(control, tip)?.SetGlobalPosition(NSettingsScreen.GetSettingTipPosition(control));
        control.MouseExited += () => NHoverTipSet.Remove(control);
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
        Log.Warn($"[LudicrousSpeed] Could not add the settings rows ({reason}).");
    }

    private sealed record Row
    (
        string Name,
        string NameKey,
        string DescriptionKey,
        Func<string[]> Labels,
        Func<SpeedConfig, int> Read,
        Func<SpeedConfig, int, SpeedConfig> Write
    );
}
