using Xunit;

namespace MatchZy.Tests
{
    public class PracticeDamageInfoLogicTests
    {
        [Fact]
        public void Cycle_RotatesThroughDetailedSimpleOff()
        {
            Assert.Equal(PracticeDamageInfoMode.Simple, PracticeDamageInfoLogic.Cycle(PracticeDamageInfoMode.Detailed));
            Assert.Equal(PracticeDamageInfoMode.Off, PracticeDamageInfoLogic.Cycle(PracticeDamageInfoMode.Simple));
            Assert.Equal(PracticeDamageInfoMode.Detailed, PracticeDamageInfoLogic.Cycle(PracticeDamageInfoMode.Off));
        }

        [Theory]
        [InlineData("detailed", PracticeDamageInfoMode.Detailed)]
        [InlineData("DETAIL", PracticeDamageInfoMode.Detailed)]
        [InlineData(" full ", PracticeDamageInfoMode.Detailed)]
        [InlineData("simple", PracticeDamageInfoMode.Simple)]
        [InlineData("basic", PracticeDamageInfoMode.Simple)]
        [InlineData("short", PracticeDamageInfoMode.Simple)]
        [InlineData("off", PracticeDamageInfoMode.Off)]
        [InlineData("none", PracticeDamageInfoMode.Off)]
        [InlineData("false", PracticeDamageInfoMode.Off)]
        [InlineData("0", PracticeDamageInfoMode.Off)]
        public void TryParseMode_ParsesKnownValues(string input, PracticeDamageInfoMode expected)
        {
            Assert.True(PracticeDamageInfoLogic.TryParseMode(input, out var mode));
            Assert.Equal(expected, mode);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("verbose")]
        public void TryParseMode_RejectsUnknownValues(string? input)
        {
            Assert.False(PracticeDamageInfoLogic.TryParseMode(input, out _));
        }

        [Theory]
        [InlineData(PracticeDamageInfoMode.Detailed, "detailed")]
        [InlineData(PracticeDamageInfoMode.Simple, "simple")]
        [InlineData(PracticeDamageInfoMode.Off, "off")]
        public void ModeLabel_ReturnsExpectedLabel(PracticeDamageInfoMode mode, string expected)
        {
            Assert.Equal(expected, PracticeDamageInfoLogic.ModeLabel(mode));
        }

        [Theory]
        [InlineData(1, "head")]
        [InlineData(2, "chest")]
        [InlineData(3, "stomach")]
        [InlineData(4, "left arm")]
        [InlineData(5, "right arm")]
        [InlineData(6, "left leg")]
        [InlineData(7, "right leg")]
        [InlineData(8, "neck")]
        [InlineData(10, "gear")]
        [InlineData(0, "")]
        [InlineData(99, "")]
        public void GetHitgroupName_MapsExpectedValues(int hitgroup, string expected)
        {
            Assert.Equal(expected, PracticeDamageInfoLogic.GetHitgroupName(hitgroup));
        }

        [Fact]
        public void FormatDetails_FormatsFullDetailsWithInvariantDecimal()
        {
            // 1000 units * 0.0254 = 25.4 m
            string details = PracticeDamageInfoLogic.FormatDetails(1, 14, 1000f);
            Assert.Equal("head, -14 AP, 25.4 m", details);
        }

        [Fact]
        public void FormatDetails_OmitsZeroArmorAndUnknownHitgroupAndNullDistance()
        {
            Assert.Equal("chest, 12.7 m", PracticeDamageInfoLogic.FormatDetails(2, 0, 500f));
            Assert.Equal("-5 AP", PracticeDamageInfoLogic.FormatDetails(0, 5, null));
            Assert.Equal("", PracticeDamageInfoLogic.FormatDetails(0, 0, null));
            Assert.Equal("", PracticeDamageInfoLogic.FormatDetails(0, 0, float.NaN));
        }
    }
}
