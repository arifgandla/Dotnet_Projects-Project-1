using ArifManagement.Dtos;
using ArifManagement.Models;
using ArifManagement.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ArifManagement.Services;

public sealed class StudentService(
    IStudentRepository students,
    IPasswordHasher<Student> passwordHasher) : IStudentService
{
    public async Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var records = await students.GetAllAsync(cancellationToken);
        return records.Select(ToDto).ToArray();
    }

    public async Task<StudentDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var student = await students.GetByIdAsync(id, cancellationToken);
        return student is null ? null : ToDto(student);
    }

    public async Task<StudentDto?> CreateAsync(CreateStudentDto request, CancellationToken cancellationToken)
    {
        var email = NormalizeEmail(request.Email);
        if (await students.EmailExistsAsync(email, null, cancellationToken))
        {
            return null;
        }

        var student = new Student
        {
            Name = request.Name.Trim(),
            Age = request.Age,
            Email = email
        };
        student.PasswordHash = passwordHasher.HashPassword(student, request.Password);

        await students.AddAsync(student, cancellationToken);
        return ToDto(student);
    }

    public async Task<StudentUpdateResult> UpdateAsync(
        int id,
        UpdateStudentDto request,
        CancellationToken cancellationToken)
    {
        var student = await students.GetByIdAsync(id, cancellationToken);
        if (student is null)
        {
            return StudentUpdateResult.NotFound;
        }

        var email = NormalizeEmail(request.Email);
        if (await students.EmailExistsAsync(email, id, cancellationToken))
        {
            return StudentUpdateResult.EmailAlreadyExists;
        }

        student.Name = request.Name.Trim();
        student.Age = request.Age;
        student.Email = email;
        await students.UpdateAsync(student, cancellationToken);
        return StudentUpdateResult.Updated;
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        students.DeleteAsync(id, cancellationToken);

    internal static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    internal static StudentDto ToDto(Student student) => new()
    {
        Id = student.Id,
        Name = student.Name,
        Age = student.Age,
        Email = student.Email
    };
}
