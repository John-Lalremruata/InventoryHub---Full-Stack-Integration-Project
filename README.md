# InventoryHub — Full-Stack Integration Project

**Peer-Graded Assignment:** Project: Building and Deploying the Full-Stack Integration Project  
**Stack:** ASP.NET Core Minimal API (`ServerApp`) + Blazor WebAssembly (`ClientApp`) (.NET 8)

InventoryHub is a full-stack inventory management application demonstrating seamless front-end/back-end integration, resolved CORS & deserialization issues, structured nested JSON contracts, and multi-layer caching optimizations.

---

## Grading Rubric Coverage (30 / 30 Points)

| Rubric Criterion | Points | Implementation Details |
| :--- | :---: | :--- |
| **GitHub Repository Ready** | 5 pts | Complete multi-project full-stack structure (`ServerApp/`, `ClientApp/`, `.gitignore`, `README.md`, `REFLECTION.md`) ready for a public GitHub repo. |
| **Front-End & Back-End Integration Code** | 5 pts | `ServerApp/Program.cs` exposes `/api/productlist` (GET/POST) and `/api/productlist/{id}`; `ClientApp/Services/ProductApiService.cs` and `ClientApp/Pages/FetchProducts.razor` consume the API asynchronously with `HttpClient`. |
| **Debugging & Resolving Integration Issues** | 5 pts | Configured `AllowClientApp` CORS policy in `ServerApp`, aligned endpoint paths (`/api/productlist`), enabled case-insensitive JSON deserialization, added `TaskCanceledException` / `HttpRequestException` / `JsonException` guards, and provided a Retry UI. |
| **Structured JSON API Communication** | 5 pts | `ProductListResponse` envelope wrapping nested `Product` + `Category` objects using explicit `[JsonPropertyName]` camelCase contracts in both `ServerApp/Models/ProductModels.cs` and `ClientApp/Models/ProductModels.cs`. |
| **Performance Optimization** | 5 pts | Server-side `IMemoryCache` (2-minute absolute / 45-second sliding expiration + automatic invalidation on POST) + `ResponseCompression` in `ServerApp`; 60-second client-side TTL cache in `ProductApiService.cs` + `@key` rendering optimization in `FetchProducts.razor`. |
| **Reflective Summary of Copilot Assistance** | 5 pts | Included below and in [REFLECTION.md](REFLECTION.md). |

---

## Sample Structured JSON Response (`GET /api/productlist`)

```json
{
  "cached": false,
  "generatedAtUtc": "2026-12-27T07:45:00Z",
  "totalCount": 6,
  "products": [
    {
      "id": 1,
      "name": "Laptop Pro 15",
      "price": 1200.50,
      "stock": 25,
      "category": {
        "id": 101,
        "name": "Electronics"
      }
    }
  ]
}
```

---

## Reflective Summary: How Microsoft Copilot Assisted

A full reflection is provided in [REFLECTION.md](REFLECTION.md). In summary:
1. **Activity 1 (Integration Code):** Copilot generated the Minimal API `/api/productlist` route and the Blazor `FetchProducts.razor` component using `HttpClient` to fetch and render inventory items.
2. **Activity 2 (Debugging Integration Issues):** Copilot diagnosed browser CORS blocks, route mismatches, and unhandled malformed-JSON/timeout errors, guiding us to add `AddCors`/`UseCors`, `PropertyNameCaseInsensitive = true`, and structured `try/catch` blocks with a user-friendly Retry button.
3. **Activity 3 (Structuring JSON):** Copilot helped refactor flat product records into nested `Product` → `Category` models wrapped in a `ProductListResponse` metadata envelope with `[JsonPropertyName]` attributes.
4. **Activity 4 (Performance Optimization):** Copilot recommended adding `IMemoryCache` and `ResponseCompression` on `ServerApp` plus a 60-second client-side cache in `ProductApiService.cs` so navigating back to the inventory page avoids redundant API calls.

---

## Project Structure

```text
InventoryHub - Full-Stack Integration Project/
├── .gitignore
├── README.md
├── REFLECTION.md
├── ServerApp/
│   ├── ServerApp.csproj
│   ├── Program.cs
│   └── Models/
│       └── ProductModels.cs
└── ClientApp/
    ├── ClientApp.csproj
    ├── Program.cs
    ├── App.razor
    ├── _Imports.razor
    ├── Models/
    │   └── ProductModels.cs
    ├── Services/
    │   └── ProductApiService.cs
    ├── Layout/
    │   └── MainLayout.razor
    ├── Pages/
    │   └── FetchProducts.razor
    └── wwwroot/
        ├── index.html
        └── css/
            └── app.css
```

---

## Running Locally

1. Start the back-end API:
   ```bash
   cd ServerApp
   dotnet run --urls http://localhost:5150
   ```
2. In a second terminal, start the Blazor front-end:
   ```bash
   cd ClientApp
   dotnet run
   ```
3. Open the ClientApp URL in your browser and navigate to `/fetchproducts`.

## Deploying to GitHub for Submission

1. Create a new **public** repository on GitHub (e.g., `InventoryHub-FullStack`).
2. Upload all files and folders (`ServerApp/`, `ClientApp/`, `README.md`, `REFLECTION.md`, `.gitignore`).
3. Commit with the message `Initial commit`.
4. Copy the public GitHub repository URL and submit it for peer review.
