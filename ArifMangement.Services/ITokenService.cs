using ArifManagement.Models;

namespace ArifManagement.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(Student student);
}
