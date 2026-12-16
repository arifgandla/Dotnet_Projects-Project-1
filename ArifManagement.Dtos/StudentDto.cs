namespace ArifManagement.Dtos;

public sealed class StudentDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int Age { get; init; }
    public string Email { get; init; } = string.Empty;
}
