// ============================================================
// Services/PortfolioService.cs — Portfolio Data Service
// ------------------------------------------------------------
// THIS IS WHERE YOU CUSTOMIZE YOUR PORTFOLIO CONTENT.
//
// ✏️  EDIT HERE:
//   - Update Developer info (name, bio, links)
//   - Add / remove Projects
//   - Edit Skills and their levels
//   - Update Education history
//
// Registered as a Singleton in Program.cs so data is shared
// efficiently across all components without re-creating it.
// ============================================================

using PortfolioApp.Models;

namespace PortfolioApp.Services;

public class PortfolioService
{
    // ══════════════════════════════════════════════════════════
    // SECTION 1 — DEVELOPER INFO
    // ✏️ EDIT HERE: Change your personal details
    // ══════════════════════════════════════════════════════════
    public Developer GetDeveloper() => new()
    {
        FullName          = "Elaiza Mae Flores",
        Title             = "Aspiring Software Developer, BSIT Student",
        Tagline           = "Don't go gentle into that good night. Code, code against the dying of the light.",
        ShortBio          = "BSIT Student",
        LongBio           = "I’m a second-year BSIT student with a strong passion for software development. I enjoy designing and creating user-friendly applications that combine functionality with creativity.",
        Location          = "Daanbantayan, Cebu, Philippines",
        AvatarPath        = "/images/avatar.jpg",    // ✏️ Replace with your photo in wwwroot/images/
        ResumeUrl         = "#",                    // ✏️ Link to your resume PDF
        Email             = "elaizambflores@gmail.com",
        GitHubUrl         = "https://github.com/elaizambflores",
        LinkedInUrl       = "https://linkedin.com/in/elaizambflores",
        TwitterUrl        = "#",
        IsAvailable       = true,
        AvailabilityLabel = "Open to internships",
    };

    // ══════════════════════════════════════════════════════════
    // SECTION 2 — PROJECTS
    // ✏️ EDIT HERE: Add, remove, or modify projects
    // ══════════════════════════════════════════════════════════
    public List<Project> GetProjects() => new()
    {
        new()
        {
            Id           = 1,
            Title        = "This Portfolio",
            Description  = "A clean, component-driven Blazor Server portfolio with a custom design system, injectable data service, and responsive layout.",
            Technologies = new() { "Blazor Server", "C#", ".NET 10", "CSS" },
            EmojiIcon    = "🎨",
            GitHubUrl    = "https://github.com/elaizambflores/FloresProj",
            LiveUrl      = "#",
        },
    };

    // ══════════════════════════════════════════════════════════
    // SECTION 3 — SKILLS
    // ✏️ EDIT HERE: Change skill names, categories, and levels
    //    Level is a percentage (0–100).
    // ══════════════════════════════════════════════════════════
    public List<Skill> GetSkills() => new()
    {
        // Frontend
        new() { Name = "Blazor / Razor",  Category = "Frontend",  Level = 10, Icon = "🔵" },
        new() { Name = "JavaScript",      Category = "Frontend",  Level = 15, Icon = "🟡" },
        new() { Name = "React",           Category = "Frontend",  Level = 0, Icon = "⚛️" },
        new() { Name = "CSS / Tailwind",  Category = "Frontend",  Level = 17, Icon = "🎨" },
        // Backend
        new() { Name = "C# / .NET",       Category = "Backend",   Level = 7, Icon = "🟣" },
        new() { Name = "Python",          Category = "Backend",   Level = 20, Icon = "🐍" },
        new() { Name = "Node.js",         Category = "Backend",   Level = 0, Icon = "🟢" },
        // Database
        new() { Name = "SQL / EF Core",   Category = "Database",  Level = 10, Icon = "🗄️" },
        new() { Name = "MongoDB",         Category = "Database",  Level = 0, Icon = "🍃" },
        // Tooling
        new() { Name = "Git / GitHub",    Category = "Tooling",   Level = 30, Icon = "🐙" },
        new() { Name = "Docker",          Category = "Tooling",   Level = 0, Icon = "🐳" },
        new() { Name = "Figma",           Category = "Design",    Level = 60, Icon = "🖌️" },
    };

    // ══════════════════════════════════════════════════════════
    // SECTION 4 — EDUCATION
    // ✏️ EDIT HERE: Update your education history
    // ══════════════════════════════════════════════════════════
    public List<Education> GetEducation() => new()
    {
        new()
        {
            Degree = "B.S. Information Technology",
            School = "Cebu Technological University - Daanbantayan Campus",
            Period = "2024 – Present",
            Note   = "Trying their best.",
        },
        new()
        {
            Degree = "Senior High School — TVL Track",
            School = "Carnaza National High School",
            Period = "2022 – 2024",
            Note   = "With Honors",
        },
    };

    // ══════════════════════════════════════════════════════════
    // SECTION 5 — CONTACT HANDLING
    // ✏️ CUSTOMIZE THIS: Replace the stub below with real logic.
    //   Options:
    //     A) Formspree  — https://formspree.io
    //     B) EmailJS    — https://www.emailjs.com
    //     C) SendGrid   — inject IEmailSender here
    //     D) SMTP       — use MailKit / System.Net.Mail
    // ══════════════════════════════════════════════════════════
    public Task<bool> SubmitContactAsync(ContactMessage msg)
    {
        // TODO: Replace with real email/API call
        Console.WriteLine($"[Contact] From={msg.Email} | Subject={msg.Subject}");
        return Task.FromResult(true); // simulate success
    }
}
