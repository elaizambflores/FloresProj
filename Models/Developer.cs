// ============================================================
// Models/Developer.cs — Personal Information Model
// ------------------------------------------------------------
// Represents all personal data shown across the portfolio.
// Populated by PortfolioService. Edit data there, not here.
// ============================================================

namespace PortfolioApp.Models;

public class Developer
{
    // ── Identity ─────────────────────────────────────────────
    public string FullName    { get; set; } = string.Empty;
    public string Title       { get; set; } = string.Empty;   // e.g. "Full-Stack Developer"
    public string Tagline     { get; set; } = string.Empty;
    public string ShortBio    { get; set; } = string.Empty;
    public string LongBio     { get; set; } = string.Empty;
    public string Location    { get; set; } = string.Empty;
    public string AvatarPath  { get; set; } = string.Empty;   // path under wwwroot/images/
    public string ResumeUrl   { get; set; } = "#";

    // ── Contact ──────────────────────────────────────────────
    public string Email       { get; set; } = string.Empty;
    public string GitHubUrl   { get; set; } = string.Empty;
    public string LinkedInUrl { get; set; } = string.Empty;
    public string TwitterUrl  { get; set; } = string.Empty;

    // ── Availability ─────────────────────────────────────────
    public bool   IsAvailable       { get; set; } = true;
    public string AvailabilityLabel { get; set; } = "Open to opportunities";
}
