using System.Diagnostics.Contracts;
using Soenneker.Enums.UnitOfTime;
using Soenneker.Extensions.DateTimeOffsets.Days;
using Soenneker.Extensions.DateTimeOffsets.Months;
using Soenneker.Extensions.DateTimeOffsets.Weeks;
using Soenneker.Extensions.DateTimeOffsets.Years;

namespace Soenneker.Extensions.DateRangeType;

/// <summary>
/// Provides date-boundary and unit mappings for date-range presets.
/// </summary>
public static class DateRangeTypeExtension
{
    [System.ThreadStatic]
    private static DateRangeBoundaries _boundaries;

    /// <summary>
    /// Resolves a date-range preset into UTC instants using local calendar boundaries in the supplied time zone.
    /// </summary>
    /// <param name="dateRangeType">The preset to resolve.</param>
    /// <param name="timeZoneInfo">The time zone whose local calendar determines the boundaries.</param>
    /// <returns>The inclusive UTC start and end. <c>Custom</c> and unsupported values return <c>(null, null)</c>.</returns>
    [Pure]
    public static (System.DateTimeOffset? startAt, System.DateTimeOffset? endAt) GetDateTimesFromRange(this Enums.DateRangeType.DateRangeType dateRangeType, System.TimeZoneInfo timeZoneInfo)
    {
        string name = dateRangeType.Name;
        if (name == nameof(Enums.DateRangeType.DateRangeType.Custom))
            return (null, null);

        System.DateTimeOffset utcNow = System.DateTimeOffset.UtcNow;

        // The calendar boundaries are stable for this zone and local date.
        // Keep the current end instant fresh even when the start is reused.
        System.DateTime localDate = GetLocalDate(utcNow, timeZoneInfo);
        ref DateRangeBoundaries bounds = ref _boundaries;
        if (!ReferenceEquals(bounds.Zone, timeZoneInfo) || bounds.Date != localDate)
            bounds = new DateRangeBoundaries { Zone = timeZoneInfo, Date = localDate };

        switch (name)
        {
            case Enums.DateRangeType.DateRangeType.TodayName:
                return (bounds.Day ??= utcNow.ToStartOfTzDay(timeZoneInfo), utcNow);
            case nameof(Enums.DateRangeType.DateRangeType.Yesterday):
                return (bounds.PreviousDay ??= utcNow.ToStartOfPreviousTzDay(timeZoneInfo),
                        bounds.PreviousDayEnd ??= utcNow.ToEndOfPreviousTzDay(timeZoneInfo));
            case nameof(Enums.DateRangeType.DateRangeType.CurrentWeek):
                return (bounds.Week ??= utcNow.ToStartOfTzWeek(timeZoneInfo), utcNow);
            case nameof(Enums.DateRangeType.DateRangeType.PreviousWeek):
                return (bounds.PreviousWeek ??= utcNow.ToStartOfPreviousTzWeek(timeZoneInfo),
                        bounds.PreviousWeekEnd ??= utcNow.ToEndOfPreviousTzWeek(timeZoneInfo));
            case nameof(Enums.DateRangeType.DateRangeType.CurrentMonth):
                return (bounds.Month ??= utcNow.ToStartOfTzMonth(timeZoneInfo), utcNow);
            case nameof(Enums.DateRangeType.DateRangeType.PreviousMonth):
                return (bounds.PreviousMonth ??= utcNow.ToStartOfPreviousTzMonth(timeZoneInfo),
                        bounds.PreviousMonthEnd ??= utcNow.ToEndOfPreviousTzMonth(timeZoneInfo));
            case nameof(Enums.DateRangeType.DateRangeType.CurrentYear):
                return (bounds.Year ??= utcNow.ToStartOfTzYear(timeZoneInfo), utcNow);
            case nameof(Enums.DateRangeType.DateRangeType.PreviousYear):
                return (bounds.PreviousYear ??= utcNow.ToStartOfPreviousTzYear(timeZoneInfo),
                        bounds.PreviousYearEnd ??= utcNow.ToEndOfPreviousTzYear(timeZoneInfo));
            default:
                return (null, null);
        }
    }

    /// <summary>
    /// Maps today and yesterday to hours and every other preset to seconds.
    /// </summary>
    /// <param name="dateRangeType">The preset whose resolution is required.</param>
    /// <returns>The resolution used for the range.</returns>
    public static UnitOfTime ToUnitOfTime(this Enums.DateRangeType.DateRangeType dateRangeType)
    {
        // TODO: add more resolution
        switch (dateRangeType.Name)
        {
            case nameof(Enums.DateRangeType.DateRangeType.Today):
            case nameof(Enums.DateRangeType.DateRangeType.Yesterday):
                return UnitOfTime.Hour;
            default:
                return UnitOfTime.Second;
        }
    }

    // Leave null-zone validation to the original preset-specific methods.
    private static System.DateTime GetLocalDate(System.DateTimeOffset instant, System.TimeZoneInfo? zone) =>
        zone is null || ReferenceEquals(zone, System.TimeZoneInfo.Utc)
            ? instant.UtcDateTime.Date
            : System.TimeZoneInfo.ConvertTime(instant, zone).Date;
}
