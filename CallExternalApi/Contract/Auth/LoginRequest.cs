namespace CallExternalApi.Contract.Auth;

public record LoginRequest(
    string Email,
    string Password
    );
