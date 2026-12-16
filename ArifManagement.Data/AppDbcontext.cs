using ArifManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace ArifManagement.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students => Set<Student>();
}