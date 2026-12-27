using Microsoft.Extensions.Caching.Memory;
using ServerApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services for OpenAPI, MemoryCache (performance optimization), and Response Compression
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

// Configure CORS so the Blazor WebAssembly ClientApp can communicate seamlessly
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClientApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseResponseCompression();
app.UseCors("AllowClientApp");

// Thread-safe seed catalog for InventoryHub
var catalogLock = new object();
var catalog = new List<Product>
{
    new()
    {
        Id = 1,
        Name = "Laptop Pro 15",
        Price = 1200.50m,
        Stock = 25,
        Category = new Category { Id = 101, Name = "Electronics" }
    },
    new()
    {
        Id = 2,
        Name = "Noise-Canceling Headphones",
        Price = 149.99m,
        Stock = 60,
        Category = new Category { Id = 102, Name = "Accessories" }
    },
    new()
    {
        Id = 3,
        Name = "Ergonomic Mechanical Keyboard",
        Price = 115.00m,
        Stock = 42,
        Category = new Category { Id = 102, Name = "Accessories" }
    },
    new()
    {
        Id = 4,
        Name = "4K UltraSharp Monitor 27\"",
        Price = 489.00m,
        Stock = 14,
        Category = new Category { Id = 101, Name = "Electronics" }
    },
    new()
    {
        Id = 5,
        Name = "USB-C Multiport Docking Station",
        Price = 89.50m,
        Stock = 85,
        Category = new Category { Id = 103, Name = "Peripherals" }
    },
    new()
    {
        Id = 6,
        Name = "Standing Desk Converter",
        Price = 249.00m,
        Stock = 9,
        Category = new Category { Id = 104, Name = "Office Furniture" }
    }
};

const string ProductCacheKey = "inventoryhub_product_list";

// Public health check endpoint
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    service = "InventoryHub ServerApp",
    timestampUtc = DateTime.UtcNow
}));

// GET /api/productlist — Returns structured JSON with server-side IMemoryCache optimization
app.MapGet("/api/productlist", (IMemoryCache cache) =>
{
    if (cache.TryGetValue(ProductCacheKey, out List<Product>? cachedProducts) && cachedProducts is not null)
    {
        return Results.Ok(new ProductListResponse
        {
            Cached = true,
            GeneratedAtUtc = DateTime.UtcNow,
            TotalCount = cachedProducts.Count,
            Products = cachedProducts
        });
    }

    List<Product> snapshot;
    lock (catalogLock)
    {
        snapshot = catalog.ToList();
    }

    cache.Set(ProductCacheKey, snapshot, new MemoryCacheEntryOptions
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2),
        SlidingExpiration = TimeSpan.FromSeconds(45)
    });

    return Results.Ok(new ProductListResponse
    {
        Cached = false,
        GeneratedAtUtc = DateTime.UtcNow,
        TotalCount = snapshot.Count,
        Products = snapshot
    });
});

// GET /api/productlist/{id} — Retrieve a single product by ID
app.MapGet("/api/productlist/{id:int}", (int id) =>
{
    Product? item;
    lock (catalogLock)
    {
        item = catalog.FirstOrDefault(p => p.Id == id);
    }

    return item is not null
        ? Results.Ok(item)
        : Results.NotFound(new { error = $"Product with ID {id} was not found." });
});

// POST /api/productlist — Add a new product and invalidate server cache
app.MapPost("/api/productlist", (Product newProduct, IMemoryCache cache) =>
{
    if (string.IsNullOrWhiteSpace(newProduct.Name) || newProduct.Price < 0 || newProduct.Stock < 0)
    {
        return Results.BadRequest(new { error = "Product name is required and price/stock must be non-negative." });
    }

    lock (catalogLock)
    {
        newProduct.Id = catalog.Count == 0 ? 1 : catalog.Max(p => p.Id) + 1;
        newProduct.Name = newProduct.Name.Trim();
        newProduct.Category ??= new Category { Id = 100, Name = "General" };
        if (string.IsNullOrWhiteSpace(newProduct.Category.Name))
        {
            newProduct.Category.Name = "General";
        }
        catalog.Add(newProduct);
    }

    // Invalidate cache so subsequent GETs immediately reflect the new item
    cache.Remove(ProductCacheKey);
    return Results.Created($"/api/productlist/{newProduct.Id}", newProduct);
});

app.Run();
