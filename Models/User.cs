namespace InternshipHub.API.Models;

public class User : BaseEntity
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "student";

    public bool EmailVerified { get; set; } = false;

    public string? Otp { get; set; }
    public DateTime? OtpExpiry{get; set;}
}