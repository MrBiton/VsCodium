using System.Diagnostics.Contracts;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FactoryAPI.Controllers;

[ApiController]
[Route("/workshops")]

public class WorkshopsController : ControllerBase
{
    private readonly PostgresContext _db;

    public WorkshopsController(PostgresContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = await _db.Workshops.ToListAsync();
        return Ok(query);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var eq = await _db.Workshops.FindAsync(id);
        return eq is null ? NotFound() : Ok(eq);
    }
    
} 