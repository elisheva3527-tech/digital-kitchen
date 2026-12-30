using System.Net.Http.Headers;
using System.Text.Json;
using server.Models;

namespace server.Services;

public class RecipeService
{
    private readonly HttpClient _http;

    public RecipeService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", config["OpenAI:ApiKey"]);
    }

    public async Task<Recipe?> Generate(List<PantryItem> items, string kosher)
    {
        // רשימה סגורה: המוצרים מהמזווה ועוד דברים בסיסיים
        var allowed = items.Select(i => i.Name)
            .Concat(new[] { "מים", "מלח", "פלפל שחור" })
            .Distinct().ToList();

        var stock = string.Join(", ", items.Select(i => $"{i.Name} ({i.Quantity} {i.Unit})"));

               var prompt = $"צור מתכון ביתי {kosher} בעברית, מנה אמיתית, מבושלת וטעימה. " +
                     $"במזווה יש: {stock}. בנוסף יש תמיד מים, מלח ופלפל שחור. " +
                     "השתמש רק במצרכים האלה, גם בתוך השלבים, ולא חייבים להשתמש בכולם. " +
                     "השתמש ביותר ממוצר אחד מהמזווה . " +

                     "ציין כמויות מדויקות, כמו כוסות, כפות או גרמים.";

        // מבנה התשובה שהמודל חייב להחזיר
        var schema = new
        {
            type = "object",
            properties = new
            {
                title = new { type = "string" },
                description = new { type = "string" },
                minutes = new { type = "integer" },
                ingredients = new
                {
                    type = "array",
                    items = new
                    {
                        type = "object",
                        properties = new
                        {
                            name = new { type = "string", @enum = allowed },
                            amount = new { type = "string" }
                        },
                        required = new[] { "name", "amount" },
                        additionalProperties = false
                    }
                },
                steps = new { type = "array", items = new { type = "string" } }
            },
            required = new[] { "title", "description", "minutes", "ingredients", "steps" },
            additionalProperties = false
        };

        var response = await _http.PostAsJsonAsync("https://api.openai.com/v1/responses", new
        {
            model = "gpt-6-luna",
            input = prompt,
            text = new { format = new { type = "json_schema", name = "recipe", strict = true, schema } }
        });

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine(await response.Content.ReadAsStringAsync());
            return null;
        }

        // מוציאים את הטקסט מתוך התשובה
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var text = json.GetProperty("output").EnumerateArray()
            .First(o => o.GetProperty("type").GetString() == "message")
            .GetProperty("content")[0].GetProperty("text").GetString();

        var recipe = JsonSerializer.Deserialize<Recipe>(text!, JsonSerializerOptions.Web);

        // בדיקה שלנו: כל מצרך חייב להיות מהרשימה
        var isValid = recipe != null && recipe.Ingredients.All(i => allowed.Contains(i.Name));
        return isValid ? recipe : null;
    }
}