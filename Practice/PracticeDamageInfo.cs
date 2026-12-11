using System;
using System.Collections.Generic;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Core.Translations;
using CounterStrikeSharp.API.Modules.Commands;

namespace MatchZy
{
    public partial class MatchZy
    {
        private readonly Dictionary<int, PracticeDamageInfoMode> practiceDamageInfoOverrides = new();

        [ConsoleCommand("css_damageinfo", "Cycle or set practice bot damage chat readout (detailed, simple, off)")]
        public void OnDamageInfoCommand(CCSPlayerController? player, CommandInfo? command)
            => HandleDamageInfoCommand(player, command?.ArgString ?? "");

        private void HandleDamageInfoCommand(CCSPlayerController? player, string arg)
        {
            if (!RequirePractice(player) || !IsPlayerValid(player) || !player!.UserId.HasValue)
                return;

            int uid = player.UserId.Value;
            string trimmed = arg.Trim();
            PracticeDamageInfoMode nextMode;
            if (string.IsNullOrEmpty(trimmed))
            {
                nextMode = PracticeDamageInfoLogic.Cycle(GetPracticeDamageInfoMode(player));
            }
            else if (!PracticeDamageInfoLogic.TryParseMode(trimmed, out nextMode))
            {
                ReplyToUserCommand(player, Localizer.ForPlayer(player, "matchzy.cc.usage", ".damageinfo [detailed|simple|off]"));
                return;
            }

            practiceDamageInfoOverrides[uid] = nextMode;
            ReplyToUserCommand(player, Localizer.ForPlayer(player, "matchzy.px.damageinfo", PracticeDamageInfoLogic.ModeLabel(nextMode)));
        }

        private void ResetPracticeDamageInfo() => practiceDamageInfoOverrides.Clear();

        private PracticeDamageInfoMode GetPracticeDamageInfoMode(CCSPlayerController player)
        {
            if (player.UserId.HasValue && practiceDamageInfoOverrides.TryGetValue(player.UserId.Value, out var mode))
                return mode;
            return PracticeDamageInfoLogic.TryParseMode(practiceDamageChat.Value, out var defaultMode)
                ? defaultMode
                : PracticeDamageInfoMode.Detailed;
        }

        private void HandlePracticeBotDamageChat(CCSPlayerController attacker, CCSPlayerController victim, EventPlayerHurt @event)
        {
            var mode = GetPracticeDamageInfoMode(attacker);
            if (mode == PracticeDamageInfoMode.Off)
                return;

            int damage = @event.DmgHealth;
            int postDamageHealth = @event.Health;
            string baseMsg = Localizer.ForPlayer(attacker, "matchzy.pracc.damage", damage, victim.PlayerName, postDamageHealth);
            if (mode == PracticeDamageInfoMode.Simple)
            {
                PrintToPlayerChat(attacker, baseMsg);
                return;
            }

            float? distanceUnits = null;
            var attackerPawn = attacker.PlayerPawn.Value;
            var victimPawn = victim.PlayerPawn.Value;
            if (attackerPawn != null && attackerPawn.IsValid && attackerPawn.AbsOrigin != null
                && victimPawn != null && victimPawn.IsValid && victimPawn.AbsOrigin != null)
            {
                var attackerOrigin = attackerPawn.AbsOrigin;
                var victimOrigin = victimPawn.AbsOrigin;
                float dx = victimOrigin.X - attackerOrigin.X;
                float dy = victimOrigin.Y - attackerOrigin.Y;
                float dz = victimOrigin.Z - attackerOrigin.Z;
                distanceUnits = MathF.Sqrt(dx * dx + dy * dy + dz * dz);
            }

            string details = PracticeDamageInfoLogic.FormatDetails(@event.Hitgroup, @event.DmgArmor, distanceUnits);
            PrintToPlayerChat(attacker, string.IsNullOrEmpty(details) ? baseMsg : $"{baseMsg} [{details}]");
        }
    }
}
