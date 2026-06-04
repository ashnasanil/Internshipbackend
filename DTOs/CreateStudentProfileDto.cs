namespace InternshipHub.API.DTOs;

public class CreateStudentProfileDto
{
    public string CollegeName { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public decimal Cgpa { get; set; }

    public int Backlogs { get; set; }

    public int PassingYear { get; set; }
    public string FullName { get; set; } = string.Empty;

public string ProfileImage { get; set; } = string.Empty;
}