using HealthTracker.Api.Models;
using Xunit;

namespace HealthTracker.Api.Tests;

public class BloodPressurePeriodTextTests
{
    [Theory]
    [InlineData("早", BloodPressurePeriod.Morning)]
    [InlineData("morning", BloodPressurePeriod.Morning)]
    [InlineData("中", BloodPressurePeriod.Noon)]
    [InlineData("晚", BloodPressurePeriod.Evening)]
    public void TryParse_ValidText_ReturnsPeriod(string text, BloodPressurePeriod expected)
    {
        var ok = BloodPressurePeriodText.TryParse(text, out var period);

        Assert.True(ok);
        Assert.Equal(expected, period);
    }

    [Fact]
    public void TryParse_InvalidText_ReturnsFalse()
    {
        var ok = BloodPressurePeriodText.TryParse("半夜", out _);

        Assert.False(ok);
    }

    [Fact]
    public void ToText_Morning_IsChinese()
    {
        Assert.Equal("早", BloodPressurePeriodText.ToText(BloodPressurePeriod.Morning));
    }
}
