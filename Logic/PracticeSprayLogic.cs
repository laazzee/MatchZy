using System;
using System.Collections.Generic;
using System.Globalization;

namespace MatchZy
{
    public sealed class PracticeSprayBurst
    {
        public string WeaponName { get; private set; } = "";
        public int ShotsFired { get; private set; }
        public int ShotsHit { get; private set; }
        public int TotalDamage { get; private set; }
        public int HeadHits { get; private set; }
        public int ChestHits { get; private set; }
        public int StomachHits { get; private set; }
        public int LimbHits { get; private set; }
        public long FirstShotMs { get; private set; }
        public long LastShotMs { get; private set; }
        public long? KillMs { get; private set; }

        public void RecordShot(string weapon, long nowMs)
        {
            WeaponName = PracticeSprayLogic.NormalizeWeaponName(weapon);
            if (ShotsFired == 0)
                FirstShotMs = nowMs;
            ShotsFired++;
            LastShotMs = nowMs;
        }

        public void RecordHit(int damage, int hitgroup, int remainingHealth, long nowMs)
        {
            ShotsHit++;
            TotalDamage += Math.Max(0, damage);

            switch (hitgroup)
            {
                case 1:
                case 8:
                    HeadHits++;
                    break;
                case 2:
                    ChestHits++;
                    break;
                case 3:
                    StomachHits++;
                    break;
                case 4:
                case 5:
                case 6:
                case 7:
                    LimbHits++;
                    break;
            }

            if (remainingHealth <= 0 && !KillMs.HasValue)
                KillMs = nowMs;
        }

        public int? TimeToKillMs()
        {
            if (!KillMs.HasValue || FirstShotMs <= 0)
                return null;
            return (int)Math.Max(0, KillMs.Value - FirstShotMs);
        }
    }

    public static class PracticeSprayLogic
    {
        private static readonly HashSet<string> NonGunWeapons = new(StringComparer.Ordinal)
        {
            "hegrenade",
            "flashbang",
            "smokegrenade",
            "molotov",
            "incgrenade",
            "decoy",
            "c4",
            "healthshot",
            "tagrenade",
            "breachcharge",
            "bumpmine",
            "shield",
            "snowball",
            "taser",
            "inferno",
            "planted_c4"
        };

        public static string NormalizeWeaponName(string? weapon)
        {
            string name = (weapon ?? "").Trim().ToLowerInvariant();
            if (name.StartsWith("weapon_", StringComparison.Ordinal))
                name = name.Substring("weapon_".Length);
            return name;
        }

        public static bool IsTrackableGun(string? weapon)
        {
            string norm = NormalizeWeaponName(weapon);
            if (string.IsNullOrEmpty(norm))
                return false;
            if (norm.Contains("knife", StringComparison.Ordinal) || norm.Contains("bayonet", StringComparison.Ordinal))
                return false;
            return !NonGunWeapons.Contains(norm);
        }

        public static string FormatSummary(PracticeSprayBurst burst)
        {
            if (burst.ShotsHit <= 0)
                return "";

            int fired = Math.Max(burst.ShotsFired, burst.ShotsHit);
            int accPct = (int)Math.Round(100.0 * Math.Min(burst.ShotsHit, fired) / fired);
            string gun = string.IsNullOrEmpty(burst.WeaponName) ? "gun" : burst.WeaponName;

            var distParts = new List<string>(4);
            if (burst.HeadHits > 0)
                distParts.Add(string.Create(CultureInfo.InvariantCulture, $"HS:{burst.HeadHits}"));
            if (burst.ChestHits > 0)
                distParts.Add(string.Create(CultureInfo.InvariantCulture, $"Chest:{burst.ChestHits}"));
            if (burst.StomachHits > 0)
                distParts.Add(string.Create(CultureInfo.InvariantCulture, $"Stom:{burst.StomachHits}"));
            if (burst.LimbHits > 0)
                distParts.Add(string.Create(CultureInfo.InvariantCulture, $"Limb:{burst.LimbHits}"));

            string summary = string.Create(
                CultureInfo.InvariantCulture,
                $"[Spray] {gun}: {burst.ShotsHit}/{fired} ({accPct}%) | {burst.TotalDamage} dmg");

            if (distParts.Count > 0)
                summary += " | " + string.Join(" ", distParts);

            if (burst.TimeToKillMs() is int ttk)
                summary += string.Create(CultureInfo.InvariantCulture, $" | TTK: {ttk}ms");

            return summary;
        }
    }
}
