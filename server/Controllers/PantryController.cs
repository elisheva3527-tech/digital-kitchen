using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PantryController : ControllerBase
{
    private readonly AppDbContext _db;

    public PantryController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<List<PantryItem>> GetAll()
    {
        return await _db.PantryItems.OrderBy(item => item.Id).ToListAsync();
    }
}