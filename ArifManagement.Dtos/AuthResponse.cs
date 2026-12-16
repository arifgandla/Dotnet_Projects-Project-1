namespace ArifManagement.Dtos;

public sealed class AuthResponse
{
    public string AccessToken { get; init; } = string.Empty;
    public DateTime ExpiresAtUtc { get; init; }
    public StudentDto Student { get; init; } = new();
}
