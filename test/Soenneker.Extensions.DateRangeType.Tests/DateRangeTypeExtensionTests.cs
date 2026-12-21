using Soenneker.Tests.HostedUnit;
using AwesomeAssertions;
using Soenneker.Extensions.DateTimeOffsets;
using Soenneker.Extensions.DateTimeOffsets.Months;
using Soenneker.Utils.TimeZones;

namespace Soenneker.Extensions.DateRangeType.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class DateRangeTypeExtensionTests : HostedUnitTest
{

    public DateRangeTypeExtensionTests(Host host) : base(host)
    {
    }

    [Test]
    public void Today_uses_the_supplied_zone_and_a_fresh_end()
    {
        var first = System.TimeZoneInfo.CreateCustomTimeZone("Same", System.TimeSpan.FromHours(3), "Test", "Test");
        var second = System.TimeZoneInfo.CreateCustomTimeZone("Same", System.TimeSpan.FromHours(-5), "Test", "Test");
        foreach (var zone in new[] { first, first, second, second, first })
        {
            var before = System.DateTimeOffset.UtcNow;
            var (start, end) = Enums.DateRangeType.DateRangeType.Today.GetDateTimesFromRange(zone);
            if (start is null || end is null || end < before || end > System.DateTimeOffset.UtcNow)
                throw new System.InvalidOperationException("Expected a current range end.");

            var localDate = System.TimeZoneInfo.ConvertTime(end.Value, zone).Date;
            if (start.Value != new System.DateTimeOffset(localDate, zone.BaseUtcOffset))
                throw new System.InvalidOperationException("Incorrect local midnight.");
        }
    }

    [Test]
    public void GetDateTimesFromRange_Today_should_give_expected()
    {
        Enums.DateRangeType.DateRangeType dateRange = Enums.DateRangeType.DateRangeType.Today;

        (System.DateTimeOffset? startAt, System.DateTimeOffset? endAt) = dateRange.GetDateTimesFromRange(Tz.Eastern);

        System.DateTimeOffset eastern1 = startAt.Value.ToTz(Tz.Eastern);

        System.DateTimeOffset eastern2 = endAt.Value.ToTz(Tz.Eastern);
    }

    [Test]
    public void GetDateTimesFromRange_Yesterday_should_give_expected()
    {
        Enums.DateRangeType.DateRangeType dateRange = Enums.DateRangeType.DateRangeType.Yesterday;

        (System.DateTimeOffset? startAt, System.DateTimeOffset? endAt) = dateRange.GetDateTimesFromRange(Tz.Eastern);

        _ = startAt.Value.ToTz(Tz.Eastern);

        _ = endAt.Value.ToTz(Tz.Eastern);
    }

    [Test]
    public void GetDateTimesFromRange_CurrentWeek_should_give_expected()
    {
        Enums.DateRangeType.DateRangeType dateRange = Enums.DateRangeType.DateRangeType.CurrentWeek;

        (System.DateTimeOffset? startAt, System.DateTimeOffset? endAt) = dateRange.GetDateTimesFromRange(Tz.Eastern);

        _ = startAt.Value.ToTz(Tz.Eastern);

        _ = endAt.Value.ToTz(Tz.Eastern);
    }

    [Test]
    public void GetDateTimesFromRange_PreviousWeek_should_give_expected()
    {
        Enums.DateRangeType.DateRangeType dateRange = Enums.DateRangeType.DateRangeType.PreviousWeek;

        (System.DateTimeOffset? startAt, System.DateTimeOffset? endAt) = dateRange.GetDateTimesFromRange(Tz.Eastern);

        _ = startAt.Value.ToTz(Tz.Eastern);
        _ = endAt.Value.ToTz(Tz.Eastern);
    }

    [Test]
    public void GetDateTimesFromRange_CurrentMonth_should_give_expected()
    {
        Enums.DateRangeType.DateRangeType dateRange = Enums.DateRangeType.DateRangeType.CurrentMonth;

        (System.DateTimeOffset? startAt, System.DateTimeOffset? endAt) = dateRange.GetDateTimesFromRange(Tz.Eastern);

        System.DateTimeOffset eastern1 = startAt.Value.ToTz(Tz.Eastern);
        eastern1.Day.Should().Be(1);

        _ = endAt.Value.ToTz(Tz.Eastern);
    }

    [Test]
    public void GetDateTimesFromRange_PreviousMonth_should_give_expected()
    {
        Enums.DateRangeType.DateRangeType dateRange = Enums.DateRangeType.DateRangeType.PreviousMonth;

        //List<DateTime>? result = dateRange.GetDateTimesFromRange();

        System.DateTimeOffset utcNow = System.DateTimeOffset.UtcNow;

        System.DateTimeOffset start = utcNow.ToStartOfPreviousTzMonth(Tz.Eastern);
        System.DateTimeOffset end = utcNow.ToEndOfPreviousTzMonth(Tz.Eastern);

        System.DateTimeOffset eastern1 = start.ToTz(Tz.Eastern);
        eastern1.Day.Should().Be(1);

        System.DateTimeOffset eastern2 = end.ToTz(Tz.Eastern);
        eastern2.Day.Should().BeGreaterThan(27);
        eastern2.Hour.Should().Be(23);
        eastern2.Minute.Should().Be(59);
    }

    [Test]
    public void GetDateTimesFromRange_PreviousYear_should_give_expected()
    {
        Enums.DateRangeType.DateRangeType dateRange = Enums.DateRangeType.DateRangeType.PreviousYear;

        (System.DateTimeOffset? startAt, System.DateTimeOffset? endAt) = dateRange.GetDateTimesFromRange(Tz.Eastern);

        System.DateTimeOffset eastern1 = startAt.Value.ToTz(Tz.Eastern);
        eastern1.Day.Should().Be(1);

        System.DateTimeOffset eastern2 = endAt.Value.ToTz(Tz.Eastern);
        eastern2.Day.Should().Be(31);
    }

    [Test]
    public void Custom_range_has_no_boundaries()
    {
        var range = Soenneker.Enums.DateRangeType.DateRangeType.Custom.GetDateTimesFromRange(System.TimeZoneInfo.Utc);
        if (range.startAt != null || range.endAt != null)
            throw new System.InvalidOperationException();
    }
}
