using System;
using System.Collections.Generic;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes.Registration;
using CounterStrikeSharp.API.Core.Translations;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Timers;

namespace MatchZy
{
    public partial class MatchZy
    {
        private const float SprayIdleFlushSeconds = 0.65f;

        private readonly Dictionary<int, bool> practiceSprayOverrides = new();
        private readonly Dictionary<int, PracticeSprayBurst> practiceSprayBursts = new();
        private readonly Dictionary<int, int> practiceSprayGenerations = new();

        private void RegisterPracticeSpray()
        {
            RegisterEventHandler<EventWeaponFire>(OnPracticeSprayWeaponFire);
        }

        [ConsoleCommand("css_spray", "Practice: toggle live spray accuracy and hit-distribution summary on bots")]
        [ConsoleCommand("css_recoil", "Practice: toggle live spray accuracy and hit-distribution summary on bots")]
        public void OnSprayCommand(CCSPlayerController? player, CommandInfo? command)
            => HandleSprayToggle(player);

        private void HandleSprayToggle(CCSPlayerController? player)
        {
            if (!RequirePractice(player) || !IsPlayerValid(player) || !player!.UserId.HasValue)
                return;

            int uid = player.UserId.Value;
            bool next = !IsPracticeSprayEnabled(player);
            practiceSprayOverrides[uid] = next;
            if (!next)
                ClearPlayerSprayBurst(uid);

            ReplyToUserCommand(player, Localizer.ForPlayer(player, next ? "matchzy.px.sprayon" : "matchzy.px.sprayoff"));
        }

        private bool IsPracticeSprayEnabled(CCSPlayerController player)
        {
            if (player.UserId.HasValue && practiceSprayOverrides.TryGetValue(player.UserId.Value, out var enabled))
                return enabled;
            return practiceSprayDefault.Value;
        }

        private void ResetPracticeSpray()
        {
            practiceSprayOverrides.Clear();
            practiceSprayBursts.Clear();
            practiceSprayGenerations.Clear();
        }

        private void ClearPlayerSprayState(int userId)
        {
            practiceSprayOverrides.Remove(userId);
            practiceSprayBursts.Remove(userId);
            practiceSprayGenerations.Remove(userId);
        }

        private void ClearPlayerSprayBurst(int userId)
        {
            practiceSprayBursts.Remove(userId);
            practiceSprayGenerations[userId] = practiceSprayGenerations.TryGetValue(userId, out var cur) ? cur + 1 : 1;
        }

        private void ScheduleSprayFlushTimer(CCSPlayerController player, int uid)
        {
            int gen = practiceSprayGenerations.TryGetValue(uid, out var cur) ? cur + 1 : 1;
            practiceSprayGenerations[uid] = gen;
            AddTimer(SprayIdleFlushSeconds, () =>
            {
                if (!isPractice || !practiceSprayGenerations.TryGetValue(uid, out var latest) || latest != gen)
                    return;
                FlushPracticeSprayBurst(player, uid);
            }, TimerFlags.STOP_ON_MAPCHANGE);
        }

        private HookResult OnPracticeSprayWeaponFire(EventWeaponFire @event, GameEventInfo info)
        {
            if (!isPractice)
                return HookResult.Continue;

            var player = @event.Userid;
            if (!IsPlayerValid(player) || player!.IsBot || !player.UserId.HasValue || !IsPracticeSprayEnabled(player))
                return HookResult.Continue;

            string weapon = @event.Weapon ?? "";
            if (!PracticeSprayLogic.IsTrackableGun(weapon))
                return HookResult.Continue;

            int uid = player.UserId.Value;
            string normWeapon = PracticeSprayLogic.NormalizeWeaponName(weapon);
            if (practiceSprayBursts.TryGetValue(uid, out var existing) && existing.ShotsFired > 0 && existing.WeaponName != normWeapon)
                FlushPracticeSprayBurst(player, uid);

            if (!practiceSprayBursts.TryGetValue(uid, out var burst))
            {
                burst = new PracticeSprayBurst();
                practiceSprayBursts[uid] = burst;
            }

            burst.RecordShot(normWeapon, Environment.TickCount64);
            ScheduleSprayFlushTimer(player, uid);
            return HookResult.Continue;
        }

        private void OnPracticeSprayBotHurt(CCSPlayerController attacker, CCSPlayerController victim, EventPlayerHurt @event)
        {
            if (!isPractice || !attacker.UserId.HasValue || !IsPracticeSprayEnabled(attacker))
                return;

            string weapon = @event.Weapon ?? "";
            if (!PracticeSprayLogic.IsTrackableGun(weapon))
                return;

            int uid = attacker.UserId.Value;
            long nowMs = Environment.TickCount64;
            if (!practiceSprayBursts.TryGetValue(uid, out var burst))
            {
                burst = new PracticeSprayBurst();
                burst.RecordShot(weapon, nowMs);
                practiceSprayBursts[uid] = burst;
                ScheduleSprayFlushTimer(attacker, uid);
            }

            burst.RecordHit(@event.DmgHealth, @event.Hitgroup, @event.Health, nowMs);
        }

        private void FlushPracticeSprayBurst(CCSPlayerController player, int uid)
        {
            if (!practiceSprayBursts.Remove(uid, out var burst))
                return;
            if (!IsPlayerValid(player) || burst.ShotsHit <= 0)
                return;

            string summary = PracticeSprayLogic.FormatSummary(burst);
            if (!string.IsNullOrEmpty(summary))
                PrintToPlayerChat(player, summary);
        }
    }
}
