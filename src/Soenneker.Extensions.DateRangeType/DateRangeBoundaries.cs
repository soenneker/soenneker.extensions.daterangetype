using System;

namespace Soenneker.Extensions.DateRangeType;

internal struct DateRangeBoundaries
{
    internal TimeZoneInfo? Zone;
    internal DateTime Date;
    internal DateTimeOffset? Day;
    internal DateTimeOffset? PreviousDay;
    internal DateTimeOffset? PreviousDayEnd;
    internal DateTimeOffset? Week;
    internal DateTimeOffset? PreviousWeek;
    internal DateTimeOffset? PreviousWeekEnd;
    internal DateTimeOffset? Month;
    internal DateTimeOffset? PreviousMonth;
    internal DateTimeOffset? PreviousMonthEnd;
    internal DateTimeOffset? Year;
    internal DateTimeOffset? PreviousYear;
    internal DateTimeOffset? PreviousYearEnd;
}
