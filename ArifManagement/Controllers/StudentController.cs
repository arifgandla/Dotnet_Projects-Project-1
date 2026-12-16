using Microsoft.AspNetCore.Mvc;
using ArifManagement.Data;
namespace ArifManagement.Api.Controllers;

public class StudentController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentController(AppDbContext context)
    {
        _context = context;
    }
}
