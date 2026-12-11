using System;
using System.Collections.Generic;
using System.Globalization;

namespace MatchZy
{
    public enum PracticeDamageInfoMode
    {
        Detailed,
        Simple,
        Off
    }

    public static class PracticeDamageInfoLogic
    {
        private const float UnitsToMeters = 0.0254f;

        public static PracticeDamageInfoMode Cycle(PracticeDamageInfoMode current) => current switch
        {
            PracticeDamageInfoMode.Detailed => PracticeDamageInfoMode.Simple,
            PracticeDamageInfoMode.Simple => PracticeDamageInfoMode.Off,
            _ => PracticeDamageInfoMode.Detailed
        };

        public static bool TryParseMode(string? value, out PracticeDamageInfoMode mode)
        {
            switch (value?.Trim().ToLowerInvariant())
            {
                case "detailed":
                case "detail":
                case "full":
                    mode = PracticeDamageInfoMode.Detailed;
                    return true;
                case "simple":
                case "basic":
                case "short":
                    mode = PracticeDamageInfoMode.Simple;
                    return true;
                case "off":
                case "none":
                case "false":
                case "0":
                    mode = PracticeDamageInfoMode.Off;
                    return true;
                default:
                    mode = PracticeDamageInfoMode.Detailed;
                    return false;
            }
        }

        public static string ModeLabel(PracticeDamageInfoMode mode) => mode switch
        {
            PracticeDamageInfoMode.Detailed => "detailed",
            PracticeDamageInfoMode.Simple => "simple",
            PracticeDamageInfoMode.Off => "off",
            _ => "detailed"
        };

        public static string GetHitgroupName(int hitgroup) => hitgroup switch
        {
            1 => "head",
            2 => "chest",
            3 => "stomach",
            4 => "left arm",
            5 => "right arm",
            6 => "left leg",
            7 => "right leg",
            8 => "neck",
            10 => "gear",
            _ => ""
        };

        public static string FormatDetails(int hitgroup, int dmgArmor, float? distanceUnits)
        {
            var parts = new List<string>(3);
            string hitgroupName = GetHitgroupName(hitgroup);
            if (!string.IsNullOrEmpty(hitgroupName))
                parts.Add(hitgroupName);

            if (dmgArmor > 0)
                parts.Add($"-{dmgArmor} AP");

            if (distanceUnits.HasValue && float.IsFinite(distanceUnits.Value) && distanceUnits.Value >= 0f)
            {
                float distMeters = distanceUnits.Value * UnitsToMeters;
                parts.Add(distMeters.ToString("0.0", CultureInfo.InvariantCulture) + " m");
            }

            return string.Join(", ", parts);
        }
    }
}
