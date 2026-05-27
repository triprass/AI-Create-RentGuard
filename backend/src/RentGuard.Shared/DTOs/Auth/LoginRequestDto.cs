namespace RentGuard.Shared.DTOs.Auth;

public record LoginRequestDto(
    string Email,
    string Password,
    bool RememberMe = false
);
