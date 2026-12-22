using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Admin;
using CounterStrikeSharp.API.Modules.Commands;
using Microsoft.Extensions.Logging;

namespace WallhackPluginCS2.Commands;

public class CommandRcon
{
    private static readonly HashSet<string> BlockedCommands =
        new(StringComparer.OrdinalIgnoreCase) { "quit", "exit", "restart", "_restart", "killserver" };

    public static void OnRconCommand(CCSPlayerController? caller, CommandInfo command)
    {
        if (caller == null || !caller.IsValid)
            return;

        if (!AdminManager.PlayerHasPermissions(caller, Globals.Config.RconPermission))
        {
            Util.ServerPrintToChat(caller, "You do not have permission to use this command.");
            return;
        }

        if (string.IsNullOrWhiteSpace(command.ArgString))
        {
            Util.ServerPrintToChat(caller, "Usage: !rcon <command>");
            return;
        }

        string cmd = command.ArgString.Trim();

        if (IsBlocked(cmd))
        {
            Globals.Plugin.Logger.LogWarning("RCON blocked for {Admin} ({SteamId}): {Command}", caller.PlayerName, caller.SteamID, cmd);
            Util.ServerPrintToChat(caller, "This command is blocked.");
            return;
        }

        Globals.Plugin.Logger.LogInformation("RCON by {Admin} ({SteamId}): {Command}", caller.PlayerName, caller.SteamID, cmd);
        Server.ExecuteCommand(cmd);

        Util.ServerPrintToChat(caller, $"Executed: {cmd}");
    }

    // One line can hold several commands ("say x; quit"). This prevents mistakes, it is not a security boundary: an alias or
    // a cfg file can still stop the server, so only give the RCON permission to trusted admins.
    private static bool IsBlocked(string line) =>
        line.Split(';', '\n', '\r')
            .Select(c => c.Trim().Split(' ', '\t')[0].Trim('"'))
            .Any(name => BlockedCommands.Contains(name));
}