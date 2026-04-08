// ============================================================
// Program.cs — Application Entry Point
// ------------------------------------------------------------
// Configures the ASP.NET Blazor Server application.
// Add additional services (e.g., HttpClient, EF Core, Auth)
// in this file using dependency injection.
// ============================================================

using PortfolioApp.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Blazor Server ────────────────────────────────────────────
// Registers Razor Components with Interactive Server rendering.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ── Application Services ──────────────────────────────────────
// Register your custom services here for dependency injection.
// CUSTOMIZE THIS: Add/remove services as your project grows.
builder.Services.AddSingleton<PortfolioService>();

var app = builder.Build();

// ── Middleware Pipeline ───────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // Serves wwwroot/ (CSS, images, JS)
app.UseAntiforgery();

// ── Route Razor Components ────────────────────────────────────
// App.razor is the root; Routes.razor handles page navigation.
app.MapRazorComponents<PortfolioApp.App>()
    .AddInteractiveServerRenderMode();

await app.RunAsync();
