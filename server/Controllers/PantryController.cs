using Microsoft.AspNetCore.Mvc;
using server.Models;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PantryController : ControllerBase
{
    private static List<PantryItem> items = new List<PantryItem>
    {
        new PantryItem { Id = 1, Name = "פילה סלמון", Zone = "מקפיא", Kosher = "פרווה", InStock = true },
        new PantryItem { Id = 2, Name = "שמנת מתוקה", Zone = "מקרר", Kosher = "חלבי", InStock = true },
        new PantryItem { Id = 3, Name = "שמן זית", Zone = "ארון יבש", Kosher = "פרווה", InStock = true }

    };

    [HttpGet]
    public List<PantryItem> GetAll()
    {
        return items;
    }
}