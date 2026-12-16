namespace ArifManagement.Dtos;

public sealed class AuthResponseDto 
{
    public string AccessToken { get; init; } = string.Empty;
    public DateTime ExpiresAtUtc { get; init; }
    public StudentDto Student { get; init; } = new();
}
