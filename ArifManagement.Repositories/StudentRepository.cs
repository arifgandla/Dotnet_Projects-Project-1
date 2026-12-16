using ArifManagement.Data;
using ArifManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ArifManagement.Repositories;

public sealed class StudentRepository(AppDbContext dbContext) : IStudentRepository
{
    public async Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.Students.AsNoTracking().OrderBy(student => student.Id).ToListAsync(cancellationToken);

    public Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Students.SingleOrDefaultAsync(student => student.Id == id, cancellationToken);

    public Task<Student?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        dbContext.Students.SingleOrDefaultAsync(student => student.Email == email, cancellationToken);

    public Task<bool> EmailExistsAsync(string email, int? exceptStudentId, CancellationToken cancellationToken) =>
        exceptStudentId.HasValue
            ? dbContext.Students.AnyAsync(student => student.Email == email && student.Id != exceptStudentId.Value, cancellationToken)
            : dbContext.Students.AnyAsync(student => student.Email == email, cancellationToken);

    public async Task AddAsync(Student student, CancellationToken cancellationToken)
    {
        await dbContext.Students.AddAsync(student, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Student student, CancellationToken cancellationToken)
    {
        dbContext.Students.Update(student);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var student = await dbContext.Students.SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (student is null)
        {
            return false;
        }

        dbContext.Students.Remove(student);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
