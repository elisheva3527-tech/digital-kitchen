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
        [HttpPost]
    public async Task<ActionResult<PantryItem>> Create(PantryItem item)
    {
        item.Id = 0;
        _db.PantryItems.Add(item);
        await _db.SaveChangesAsync();
        return Ok(item);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PantryItem changed)
    {
        var item = await _db.PantryItems.FindAsync(id);
        if (item == null) return NotFound();

        item.Name = changed.Name;
        item.Zone = changed.Zone;
        item.Kosher = changed.Kosher;
        item.InStock = changed.InStock;
        item.Quantity = changed.Quantity;
        item.Unit = changed.Unit;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.PantryItems.FindAsync(id);
        if (item == null) return NotFound();

        _db.PantryItems.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}