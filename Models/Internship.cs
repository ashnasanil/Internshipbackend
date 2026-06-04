namespace InternshipHub.API.Models;

public class Internship : BaseEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public decimal MinimumCgpa { get; set; }

    public int MaximumBacklogs { get; set; }

    public string Department { get; set; } = string.Empty;

    public DateTime Deadline { get; set; }

    public int MaxApplicants { get; set; }

    public int CreatedBy { get; set; }
}