namespace InternshipHub.API.Models;

public class StudyMaterial : BaseEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string FileUrl { get; set; } = string.Empty;

    public int UploadedBy { get; set; }

    // NEW

    public int InternshipId
    {
        get; set;
    }
}