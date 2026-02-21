namespace CallExternalApi.Contract.Auth;

public record ResponseAuth(
    string Id ,
    string? Email,
    string FirstName,
    string LastName,
    string Token,
    int ExpireIn,
    string RefreshToken,
    DateTime RefreshTokenExpiration
    )
{
    public DateTime Expire { get; set; } = DateTime.Now.AddMinutes(ExpireIn);
}
