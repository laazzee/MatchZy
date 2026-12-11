using Xunit;

namespace MatchZy.Tests
{
    public class PracticeSprayLogicTests
    {
        [Theory]
        [InlineData("weapon_ak47", "ak47")]
        [InlineData("AK47", "ak47")]
        [InlineData(" weapon_m4a1_silencer ", "m4a1_silencer")]
        [InlineData("", "")]
        [InlineData(null, "")]
        public void NormalizeWeaponName_StripsPrefixAndLowercases(string? input, string expected)
        {
            Assert.Equal(expected, PracticeSprayLogic.NormalizeWeaponName(input));
        }

        [Theory]
        [InlineData("weapon_ak47", true)]
        [InlineData("deagle", true)]
        [InlineData("weapon_awp", true)]
        [InlineData("weapon_knife", false)]
        [InlineData("weapon_bayonet", false)]
        [InlineData("weapon_hegrenade", false)]
        [InlineData("weapon_flashbang", false)]
        [InlineData("weapon_smokegrenade", false)]
        [InlineData("weapon_molotov", false)]
        [InlineData("weapon_incgrenade", false)]
        [InlineData("weapon_decoy", false)]
        [InlineData("weapon_c4", false)]
        [InlineData("weapon_taser", false)]
        [InlineData("inferno", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsTrackableGun_FiltersNonGuns(string? weapon, bool expected)
        {
            Assert.Equal(expected, PracticeSprayLogic.IsTrackableGun(weapon));
        }

        [Fact]
        public void FormatSummary_IncludesKillAndTtk()
        {
            var burst = new PracticeSprayBurst();
            burst.RecordShot("weapon_ak47", 1000);
            burst.RecordHit(27, 2, 73, 1005); // chest
            burst.RecordShot("weapon_ak47", 1100);
            burst.RecordShot("weapon_ak47", 1200);
            burst.RecordHit(34, 3, 39, 1205); // stomach
            burst.RecordShot("weapon_ak47", 1300);
            burst.RecordHit(108, 1, 0, 1305); // head kill

            string summary = PracticeSprayLogic.FormatSummary(burst);
            Assert.Equal("[Spray] ak47: 3/4 (75%) | 169 dmg | HS:1 Chest:1 Stom:1 | TTK: 305ms", summary);
        }

        [Fact]
        public void FormatSummary_OneTapHasZeroTtk()
        {
            var burst = new PracticeSprayBurst();
            burst.RecordShot("ak47", 5000);
            burst.RecordHit(110, 1, 0, 5000);

            Assert.Equal("[Spray] ak47: 1/1 (100%) | 110 dmg | HS:1 | TTK: 0ms", PracticeSprayLogic.FormatSummary(burst));
        }

        [Fact]
        public void FormatSummary_NoKillOmitsTtkAndBucketsNeckAndLimbs()
        {
            var burst = new PracticeSprayBurst();
            burst.RecordShot("m4a1", 2000);
            burst.RecordHit(25, 8, 75, 2005); // neck -> HS
            burst.RecordShot("m4a1", 2100);
            burst.RecordHit(20, 4, 55, 2105); // left arm -> Limb
            burst.RecordShot("m4a1", 2200);
            burst.RecordHit(18, 7, 37, 2205); // right leg -> Limb

            Assert.Equal("[Spray] m4a1: 3/3 (100%) | 63 dmg | HS:1 Limb:2", PracticeSprayLogic.FormatSummary(burst));
        }

        [Fact]
        public void FormatSummary_MultiPelletClampsAccuracyTo100Percent()
        {
            var burst = new PracticeSprayBurst();
            burst.RecordShot("xm1014", 1000);
            burst.RecordHit(20, 2, 80, 1002);
            burst.RecordHit(20, 2, 60, 1002);
            burst.RecordHit(20, 3, 40, 1002);

            Assert.Equal("[Spray] xm1014: 3/3 (100%) | 60 dmg | Chest:2 Stom:1", PracticeSprayLogic.FormatSummary(burst));
        }

        [Fact]
        public void FormatSummary_ZeroHitsReturnsEmptyString()
        {
            var burst = new PracticeSprayBurst();
            burst.RecordShot("ak47", 1000);
            burst.RecordShot("ak47", 1100);

            Assert.Equal("", PracticeSprayLogic.FormatSummary(burst));
        }
    }
}
