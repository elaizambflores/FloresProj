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
        FullName          = "Elaiza Mae B. Flores",
        Title             = "Aspiring Software Developer, BSIT Student",
        Tagline           = "Hatdog",
        ShortBio          = "BSIT Student",
        LongBio           = "I’m a second-year BSIT student with a strong passion for software development. I enjoy designing and creating user-friendly applications that combine functionality with creativity.",
        Location          = "Daanbantayan, Cebu, Philippines",
        AvatarPath        = "images/avatar.jpg",    // ✏️ Replace with your photo in wwwroot/images/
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
            Title        = "StudyBuddy",
            Description  = "A collaborative flashcard and Pomodoro timer app built to help students study smarter. Features real-time syncing across devices, progress charts, and spaced-repetition scheduling.",
            Technologies = new() { "Blazor", "C#", "SignalR", "SQLite", "EF Core" },
            EmojiIcon    = "📚",
            GitHubUrl    = "https://github.com/alexrivera/studybuddy",
            LiveUrl      = "https://studybuddy.example.com",
            IsFeatured   = true,
        },
        new()
        {
            Id           = 2,
            Title        = "PetPal Tracker",
            Description  = "A mobile-first pet health tracker for logging vaccinations, feeding schedules, and vet appointments. Built at a 24-hour hackathon, won 2nd place.",
            Technologies = new() { "React", "TypeScript", "Node.js", "MongoDB" },
            EmojiIcon    = "🐾",
            GitHubUrl    = "https://github.com/alexrivera/petpal",
            IsFeatured   = true,
        },
        new()
        {
            Id           = 3,
            Title        = "MiniJSON Parser",
            Description  = "A zero-dependency JSON parser written in pure Python as a deep-dive into parsing theory. Includes a full test suite and supports all JSON spec edge cases.",
            Technologies = new() { "Python", "pytest" },
            EmojiIcon    = "⚙️",
            GitHubUrl    = "https://github.com/alexrivera/minijson",
        },
        new()
        {
            Id           = 4,
            Title        = "This Portfolio",
            Description  = "A clean, component-driven Blazor Server portfolio with a custom design system, injectable data service, and responsive layout.",
            Technologies = new() { "Blazor Server", "C#", ".NET 10", "CSS" },
            EmojiIcon    = "🎨",
            GitHubUrl    = "https://github.com/alexrivera/portfolio",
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
        new() { Name = "Blazor / Razor",  Category = "Frontend",  Level = 88, Icon = "🔵" },
        new() { Name = "JavaScript",      Category = "Frontend",  Level = 78, Icon = "🟡" },
        new() { Name = "React",           Category = "Frontend",  Level = 72, Icon = "⚛️" },
        new() { Name = "CSS / Tailwind",  Category = "Frontend",  Level = 80, Icon = "🎨" },
        // Backend
        new() { Name = "C# / .NET",       Category = "Backend",   Level = 90, Icon = "🟣" },
        new() { Name = "Python",          Category = "Backend",   Level = 82, Icon = "🐍" },
        new() { Name = "Node.js",         Category = "Backend",   Level = 68, Icon = "🟢" },
        // Database
        new() { Name = "SQL / EF Core",   Category = "Database",  Level = 74, Icon = "🗄️" },
        new() { Name = "MongoDB",         Category = "Database",  Level = 65, Icon = "🍃" },
        // Tooling
        new() { Name = "Git / GitHub",    Category = "Tooling",   Level = 92, Icon = "🐙" },
        new() { Name = "Docker",          Category = "Tooling",   Level = 60, Icon = "🐳" },
        new() { Name = "Figma",           Category = "Design",    Level = 70, Icon = "🖌️" },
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
