using ArifManagement.Dtos;
using ArifManagement.Models;
using ArifManagement.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ArifManagement.Services;

public sealed class AuthService(
    IStudentRepository students,
    IPasswordHasher<Student> passwordHasher,
    ITokenService tokenService) : IAuthService
{
    public async Task<AuthResponseDto?> RegisterAsync(RegisterRequestdto request, CancellationToken cancellationToken)
    {
        var email = StudentService.NormalizeEmail(request.Email);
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
        return CreateResponse(student);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken)
    {
        var email = StudentService.NormalizeEmail(request.Email);
        var student = await students.GetByEmailAsync(email, cancellationToken);
        if (student is null || passwordHasher.VerifyHashedPassword(student, student.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return CreateResponse(student);
    }

    private AuthResponseDto CreateResponse(Student student)
    {
        var (token, expiresAtUtc) = tokenService.CreateToken(student);
        return new AuthResponseDto
        {
            AccessToken = token,
            ExpiresAtUtc = expiresAtUtc,
            Student = StudentService.ToDto(student)
        };
    }
}
