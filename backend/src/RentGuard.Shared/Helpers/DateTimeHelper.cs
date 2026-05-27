namespace RentGuard.Shared.Helpers;

/// <summary>
/// Date/time utility helpers for Indonesian locale.
/// </summary>
public static class DateTimeHelper
{
    private static readonly TimeZoneInfo WibTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");

    public static DateTime ToWib(DateTime utcDateTime) =>
        TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, WibTimeZone);

    public static DateTime ToUtc(DateTime wibDateTime) =>
        TimeZoneInfo.ConvertTimeToUtc(wibDateTime, WibTimeZone);

    public static DateTime NowWib() => ToWib(DateTime.UtcNow);

    public static string FormatIndonesian(DateTime date) =>
        date.ToString("dd MMMM yyyy", new System.Globalization.CultureInfo("id-ID"));

    public static string FormatCurrency(decimal amount) =>
        amount.ToString("C0", new System.Globalization.CultureInfo("id-ID"));
}
