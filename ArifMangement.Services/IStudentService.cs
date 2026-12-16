using ArifManagement.Dtos;

namespace ArifManagement.Services;

public interface IStudentService
{
    Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<StudentDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<StudentDto?> CreateAsync(CreateStudentDto request, CancellationToken cancellationToken);
    Task<StudentUpdateResult> UpdateAsync(int id, UpdateStudentDto request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}

public enum StudentUpdateResult
{
    Updated,
    NotFound,
    EmailAlreadyExists
}
