using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ClientApp;
using ClientApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Base URL of the InventoryHub ServerApp API (update port if running on a custom local port)
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5150/";

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl),
    Timeout = TimeSpan.FromSeconds(15)
});

// Register cached product API service to avoid redundant network calls across navigation
builder.Services.AddScoped<ProductApiService>();

await builder.Build().RunAsync();
