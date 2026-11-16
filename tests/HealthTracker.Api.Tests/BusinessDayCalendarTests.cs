using HealthTracker.Api.Infrastructure;
using Xunit;

namespace HealthTracker.Api.Tests;

public class BusinessDayCalendarTests
{
    [Fact]
    public void SubtractBusinessDays_FromFriday_BackThree_IsTuesday()
    {
        // 2026-11-13 是週五；往前 3 個工作日應為週二 2026-11-10
        var friday = new DateOnly(2026, 11, 13);

        var result = BusinessDayCalendar.SubtractBusinessDays(friday, 3);

        Assert.Equal(new DateOnly(2026, 11, 10), result);
    }

    [Fact]
    public void IsWeekend_Saturday_IsTrue()
    {
        Assert.True(BusinessDayCalendar.IsWeekend(new DateOnly(2026, 11, 14)));
    }

    [Fact]
    public void SubtractBusinessDays_Negative_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            BusinessDayCalendar.SubtractBusinessDays(new DateOnly(2026, 11, 13), -1));
    }
}
