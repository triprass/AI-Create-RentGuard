namespace RentGuard.Shared.Constants;

/// <summary>
/// Application-wide constants. Avoid magic strings/numbers.
/// </summary>
public static class AppConstants
{
    public static class App
    {
        public const string Name = "RentGuard Finance";
        public const string Version = "1.0.0";
        public const string Description = "Kelola Keuangan Rental dengan Mudah";
    }

    public static class Pagination
    {
        public const int DefaultPageNumber = 1;
        public const int DefaultPageSize = 10;
        public const int MaxPageSize = 100;
    }

    public static class Cache
    {
        public const int DefaultExpirationMinutes = 30;
        public const int ShortExpirationMinutes = 5;
        public const int LongExpirationHours = 24;
    }

    public static class Jwt
    {
        public const string Issuer = "RentGuardAPI";
        public const string Audience = "RentGuardClient";
        public const int AccessTokenExpirationMinutes = 60;
        public const int RefreshTokenExpirationDays = 30;
    }

    public static class Roles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string Manager = "Manager";
        public const string Staff = "Staff";
        public const string Customer = "Customer";
    }

    public static class DateFormat
    {
        public const string Default = "yyyy-MM-dd";
        public const string WithTime = "yyyy-MM-dd HH:mm:ss";
        public const string Display = "dd MMMM yyyy";
    }

    public static class Currency
    {
        public const string Code = "IDR";
        public const string Symbol = "Rp";
        public const string Locale = "id-ID";
    }
}
