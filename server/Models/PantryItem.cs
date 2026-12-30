using System.ComponentModel.DataAnnotations.Schema;

namespace server.Models;

[Table("pantry_items")]
public class PantryItem
{
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = "";

    [Column("zone")]
    public string Zone { get; set; } = "";

    [Column("kosher")]
    public string Kosher { get; set; } = "";

    [Column("in_stock")]
    public bool InStock { get; set; }

        [Column("quantity")]
    public decimal Quantity { get; set; }

    [Column("unit")]
    public string Unit { get; set; } = "";
}