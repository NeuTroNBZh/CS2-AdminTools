using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using WallhackPluginCS2.Commands;

namespace WallhackPluginCS2.Modules;

public class God
{
    public static void OnTick()
    {
        foreach (var player in Globals.GodPlayers.ToList())
        {
            if (!Util.IsPlayerValid(player) || !player.PawnIsAlive)
                continue;

            var pawn = player.PlayerPawn?.Value;
            if (pawn == null || !pawn.IsValid)
                continue;

            // Healing alone does not stop a hit that kills at once. Set again every tick: a respawn restores it.
            pawn.TakesDamage = false;
            if (pawn.Health >= pawn.MaxHealth)
                continue;

            pawn.Health = pawn.MaxHealth;
            Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iHealth");
        }
    }

    public static HookResult OnPlayerDisconnect(EventPlayerDisconnect @event, GameEventInfo info)
    {
        var player = @event.Userid;
        if (player != null)
            Globals.GodPlayers.Remove(player);

        return HookResult.Continue;
    }

    public static void Setup()
    {
        Globals.Plugin.RegisterEventHandler<EventPlayerDisconnect>(OnPlayerDisconnect);

        Globals.Plugin.AddCommand("css_god", "Toggle god mode for a player", CommandGod.OnGodCommand);
        Globals.Plugin.AddCommand("god", "Toggle god mode for a player", CommandGod.OnGodCommand);
    }

    public static void ResetPlayer(CCSPlayerController player)
    {
        var pawn = player.PlayerPawn?.Value;
        if (pawn != null && pawn.IsValid)
            pawn.TakesDamage = true;
    }

    public static void Cleanup()
    {
        foreach (var player in Globals.GodPlayers.ToList())
        {
            if (Util.IsPlayerValid(player))
                ResetPlayer(player);
        }
        Globals.GodPlayers.Clear();
    }
}
