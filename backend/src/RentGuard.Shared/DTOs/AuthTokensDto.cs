namespace RentGuard.Shared.DTOs;

public sealed record AuthTokensDto(string AccessToken, string RefreshToken, DateTime ExpiresAtUtc);
