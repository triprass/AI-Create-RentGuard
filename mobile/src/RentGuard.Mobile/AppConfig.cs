namespace RentGuard.Mobile;

/// <summary>
/// Application configuration constants.
/// Override via environment-specific config or build variables.
/// </summary>
public static class AppConfig
{
#if DEBUG
    public const string ApiBaseUrl = "http://10.0.2.2:5000/api/v1/"; // Android emulator localhost
#else
    public const string ApiBaseUrl = "https://api.rentguard.id/api/v1/";
#endif

    public const string AppVersion = "1.0.0";
    public const string AppName = "RentGuard Finance";
    public const string AppTagline = "Kelola Keuangan Rental dengan Mudah";

    public static class StorageKeys
    {
        public const string AccessToken = "rg_access_token";
        public const string RefreshToken = "rg_refresh_token";
        public const string UserId = "rg_user_id";
        public const string UserProfile = "rg_user_profile";
        public const string BiometricEnabled = "rg_biometric_enabled";
    }

    public static class Database
    {
        public const string FileName = "rentguard_local.db";
    }
}
