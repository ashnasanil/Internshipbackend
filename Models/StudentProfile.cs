namespace InternshipHub.API.Models;

public class StudentProfile : BaseEntity
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string CollegeName { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public decimal Cgpa { get; set; }

    public int Backlogs { get; set; }

    public int PassingYear { get; set; }

    public string ResumeUrl { get; set; } = string.Empty;

    public User? User { get; set; }
    public string FullName { get; set; } = string.Empty;

public string ProfileImage { get; set; } = string.Empty;
}