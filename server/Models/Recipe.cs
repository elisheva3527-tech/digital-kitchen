namespace server.Models;

public class Recipe
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int Minutes { get; set; }
    public List<RecipeIngredient> Ingredients { get; set; } = new();
    public List<string> Steps { get; set; } = new();
}

public class RecipeIngredient
{
    public string Name { get; set; } = "";
    public string Amount { get; set; } = "";
}

public class RecipeRequest
{
    public string Kosher { get; set; } = "";
}