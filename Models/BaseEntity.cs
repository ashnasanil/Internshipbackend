namespace InternshipHub.API.Models;

public class BaseEntity
{
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public bool IsActive { get; set; } = true;
}