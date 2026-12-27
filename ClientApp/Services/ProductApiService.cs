using System.Net.Http.Json;
using System.Text.Json;
using ClientApp.Models;

namespace ClientApp.Services;

/// <summary>
/// Manages front-end communication with ServerApp's /api/productlist endpoint.
/// Implements client-side caching (60s TTL), resilient JSON deserialization,
/// and structured error handling to prevent redundant API calls and crashes.
/// </summary>
public class ProductApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private ProductListResponse? _cachedResponse;
    private DateTime _cacheExpiresAtUtc = DateTime.MinValue;
    private readonly TimeSpan _cacheDuration = TimeSpan.FromSeconds(60);

    public ProductApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<(ProductListResponse? Data, bool FromClientCache, string? Error)> GetProductsAsync(
        bool forceRefresh = false,
        CancellationToken cancellationToken = default)
    {
        // Return cached response if still fresh and refresh wasn't explicitly requested
        if (!forceRefresh && _cachedResponse is not null && DateTime.UtcNow < _cacheExpiresAtUtc)
        {
            return (_cachedResponse, true, null);
        }

        try
        {
            using var response = await _httpClient.GetAsync("api/productlist", cancellationToken);
            response.EnsureSuccessStatusCode();

            var rawJson = await response.Content.ReadAsStringAsync(cancellationToken);
            var parsed = JsonSerializer.Deserialize<ProductListResponse>(rawJson, JsonOptions);

            if (parsed is null || parsed.Products is null)
            {
                return (null, false, "The API returned an empty or malformed JSON response.");
            }

            _cachedResponse = parsed;
            _cacheExpiresAtUtc = DateTime.UtcNow.Add(_cacheDuration);
            return (parsed, false, null);
        }
        catch (TaskCanceledException)
        {
            return (null, false, "The request to the InventoryHub API timed out. Please verify ServerApp is running.");
        }
        catch (HttpRequestException ex)
        {
            return (null, false, $"Network or CORS error while contacting the API: {ex.Message}");
        }
        catch (JsonException ex)
        {
            return (null, false, $"Failed to parse JSON response from the API: {ex.Message}");
        }
        catch (Exception ex)
        {
            return (null, false, $"Unexpected error loading products: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> AddProductAsync(Product newProduct)
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync("api/productlist", newProduct);
            if (!response.IsSuccessStatusCode)
            {
                return (false, $"API returned status {(int)response.StatusCode} when adding product.");
            }

            // Invalidate client cache so the next fetch shows the newly created item
            InvalidateCache();
            return (true, $"Added \"{newProduct.Name}\" to inventory.");
        }
        catch (Exception ex)
        {
            return (false, $"Unable to add product: {ex.Message}");
        }
    }

    public void InvalidateCache()
    {
        _cachedResponse = null;
        _cacheExpiresAtUtc = DateTime.MinValue;
    }
}
