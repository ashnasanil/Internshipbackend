namespace InternshipHub.API.DTOs;

public class CreateFeedbackDto
{
    public int InternshipId { get; set; }

    public string Message { get; set; } = string.Empty;

    public int Rating { get; set; }

    public bool IsAnonymous { get; set; } = true;
}