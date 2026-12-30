namespace server.Models;

public class PantryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Zone { get; set; } = "";
    public string Kosher { get; set; } = "";
    public bool InStock { get; set; }
}