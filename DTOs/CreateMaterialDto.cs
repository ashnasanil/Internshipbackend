namespace InternshipHub.API.DTOs;

public class CreateMaterialDto
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string FileUrl { get; set; } = string.Empty;

    // NEW

    public int InternshipId
    {
        get; set;
    }
}