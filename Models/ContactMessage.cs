// ============================================================
// Models/ContactMessage.cs — Contact Form Model
// ------------------------------------------------------------
// Holds the data submitted via the Contact page form.
// Extend with [Required], [EmailAddress] data annotations
// if you add a Blazor EditForm with DataAnnotationsValidator.
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace PortfolioApp.Models;

public class ContactMessage
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100)]
    public string Name    { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email   { get; set; } = string.Empty;

    [Required(ErrorMessage = "Subject is required.")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message is required.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Message must be 10–2000 characters.")]
    public string Message { get; set; } = string.Empty;
}
