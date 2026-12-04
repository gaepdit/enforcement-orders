namespace Enfo.Domain.Utils;

public static class DateOnlyUtils
{
    public static DateOnly ToDateOnly(this DateTime datetime) => DateOnly.FromDateTime(datetime);
    public static DateOnly? ToDateOnly(this DateTime? datetime) => datetime?.ToDateOnly();
}
