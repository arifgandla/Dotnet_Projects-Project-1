
using System.ComponentModel.DataAnnotations;
namespace ArifManagement.Dtos;

public class UpdateStudentDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(3, 100)]
    public int Age { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
}
