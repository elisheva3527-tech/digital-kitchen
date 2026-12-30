using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Models;
using server.Services;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly RecipeService _recipes;

    public RecipesController(AppDbContext db, RecipeService recipes)
    {
        _db = db;
        _recipes = recipes;
    }

    [HttpPost("generate")]
    public async Task<ActionResult<Recipe>> Generate(RecipeRequest request)
    {
        var items = await _db.PantryItems.Where(i => i.InStock).ToListAsync();

        // הפרדה בין בשר לחלב, עוד לפני שפונים ל-AI
        items = items.Where(i => i.Kosher == "פרווה" || i.Kosher == request.Kosher).ToList();
        if (items.Count == 0) return BadRequest();

        var recipe = await _recipes.Generate(items, request.Kosher);
        if (recipe == null) return StatusCode(502);

        return Ok(recipe);
    }
}