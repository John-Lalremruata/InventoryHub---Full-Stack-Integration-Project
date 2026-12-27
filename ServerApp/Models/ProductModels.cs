using System.Text.Json.Serialization;

namespace ServerApp.Models;

/// <summary>
/// Nested category structure serialized cleanly in JSON API responses.
/// </summary>
public class Category
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// Product entity returned by InventoryHub's /api/productlist endpoint.
/// </summary>
public class Product
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public decimal Price { get; set; }

    [JsonPropertyName("stock")]
    public int Stock { get; set; }

    [JsonPropertyName("category")]
    public Category Category { get; set; } = new();
}

/// <summary>
/// Structured JSON envelope for product list responses.
/// </summary>
public class ProductListResponse
{
    [JsonPropertyName("cached")]
    public bool Cached { get; set; }

    [JsonPropertyName("generatedAtUtc")]
    public DateTime GeneratedAtUtc { get; set; }

    [JsonPropertyName("totalCount")]
    public int TotalCount { get; set; }

    [JsonPropertyName("products")]
    public List<Product> Products { get; set; } = new();
}
