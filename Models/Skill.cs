// ============================================================
// Models/Skill.cs — Skill Model
// ------------------------------------------------------------
// Represents a single skill entry on the About page.
// Level is a percentage (0–100) used for the progress bar.
// ============================================================

namespace PortfolioApp.Models;

public class Skill
{
    public string Name     { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;  // e.g. "Frontend", "Backend"
    public int    Level    { get; set; } = 75;             // 0–100 percentage
    public string Icon     { get; set; } = "⚙️";
}
