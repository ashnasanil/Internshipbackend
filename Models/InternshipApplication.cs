namespace InternshipHub.API.Models;

public class InternshipApplication : BaseEntity
{
    public int Id { get; set; }

    public int InternshipId { get; set; }

    public int StudentId { get; set; }

    public string Status { get; set; } = "Pending";

    public DateTime AppliedAt { get; set; } = DateTime.Now;

    public Internship? Internship { get; set; }

    public User? Student { get; set; }
}