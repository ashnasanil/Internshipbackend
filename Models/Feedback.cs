namespace InternshipHub.API.Models;

public class Feedback : BaseEntity
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int InternshipId { get; set; }

    public string Message { get; set; } = string.Empty;

    public int Rating { get; set; }

    public bool IsAnonymous { get; set; } = true;

    public User? Student { get; set; }

    public Internship? Internship { get; set; }
}