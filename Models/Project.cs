// ============================================================
// Models/Project.cs — Portfolio Project Model
// ------------------------------------------------------------
// Represents a single project shown on the Projects page.
// Edit project data in Services/PortfolioService.cs.
// ============================================================

namespace PortfolioApp.Models;

public class Project
{
    public int    Id           { get; set; }
    public string Title        { get; set; } = string.Empty;
    public string Description  { get; set; } = string.Empty;
    public string ImagePath    { get; set; } = string.Empty;  // wwwroot/images/
    public string EmojiIcon    { get; set; } = "💡";          // fallback when no image
    public string? GitHubUrl   { get; set; }
    public string? LiveUrl     { get; set; }
    public bool   IsFeatured   { get; set; } = false;
    public List<string> Technologies { get; set; } = new();
}
