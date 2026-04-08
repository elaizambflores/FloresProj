// ============================================================
// Models/Education.cs — Education Entry Model
// ============================================================

namespace PortfolioApp.Models;

public class Education
{
    public string Degree     { get; set; } = string.Empty;
    public string School     { get; set; } = string.Empty;
    public string Period     { get; set; } = string.Empty;  // e.g. "2022 – Present"
    public string? Note      { get; set; }                  // e.g. "Dean's List"
}
