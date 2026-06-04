using InternshipHub.API.Data;
using InternshipHub.API.DTOs;
using InternshipHub.API.Models;

using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Security.Claims;

namespace InternshipHub.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]

public class StudentController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StudentController(
        ApplicationDbContext context
    )
    {
        _context = context;
    }

    // =========================
    // CREATE PROFILE
    // =========================

    [Authorize(Roles = "student")]
    [HttpPost("profile")]

    public IActionResult CreateProfile(
        CreateStudentProfileDto dto
    )
    {
        var userId = int.Parse(

            User.FindFirst(
                ClaimTypes.NameIdentifier
            )!.Value
        );

        var existingProfile =

            _context.StudentProfiles

            .FirstOrDefault(x =>
                x.UserId == userId
            );

        if (existingProfile != null)
        {
            return BadRequest(
                "Profile already exists"
            );
        }

        var profile =
            new StudentProfile
            {
                UserId = userId,

                FullName =
                    dto.FullName,

                ProfileImage =
                    dto.ProfileImage,

                CollegeName =
                    dto.CollegeName,

                Department =
                    dto.Department,

                Cgpa =
                    dto.Cgpa,

                Backlogs =
                    dto.Backlogs,

                PassingYear =
                    dto.PassingYear
            };

        _context.StudentProfiles
            .Add(profile);

        _context.SaveChanges();

        return Ok(
            "Student profile created"
        );
    }

    // =========================
    // GET PROFILE
    // =========================

    [Authorize(Roles = "student")]
    [HttpGet("profile")]

    public IActionResult GetProfile()
    {
        var userId = int.Parse(

            User.FindFirst(
                ClaimTypes.NameIdentifier
            )!.Value
        );

        var profile =

            _context.StudentProfiles

            .FirstOrDefault(x =>
                x.UserId == userId
            );

        if (profile == null)
        {
            return NotFound(
                "Profile not found"
            );
        }

        return Ok(new
        {
            profile.FullName,

            profile.ProfileImage,

            profile.CollegeName,

            profile.Department,

            profile.Cgpa,

            profile.Backlogs,

            profile.PassingYear
        });
    }

    // =========================
    // UPDATE PROFILE
    // =========================

    [Authorize(Roles = "student")]
    [HttpPut("profile")]

    public IActionResult UpdateProfile(
        CreateStudentProfileDto dto
    )
    {
        var userId = int.Parse(

            User.FindFirst(
                ClaimTypes.NameIdentifier
            )!.Value
        );

        var profile =

            _context.StudentProfiles

            .FirstOrDefault(x =>
                x.UserId == userId
            );

        if (profile == null)
        {
            return NotFound(
                "Profile not found"
            );
        }

        profile.FullName =
            dto.FullName;

        profile.ProfileImage =
            dto.ProfileImage;

        profile.CollegeName =
            dto.CollegeName;

        profile.Department =
            dto.Department;

        profile.Cgpa =
            dto.Cgpa;

        profile.Backlogs =
            dto.Backlogs;

        profile.PassingYear =
            dto.PassingYear;

        _context.SaveChanges();

        return Ok(
            "Profile updated successfully"
        );
    }

    // =========================
    // UPLOAD PROFILE IMAGE
    // =========================

    [Authorize(Roles = "student")]
    [HttpPost("upload-profile-image")]

    public async Task<IActionResult>
    UploadProfileImage(IFormFile file)
    {
        if (
            file == null ||

            file.Length == 0
        )
        {
            return BadRequest(
                "No image selected"
            );
        }

        var uploadsFolder =

            Path.Combine(

                Directory.GetCurrentDirectory(),

                "wwwroot",

                "uploads"
            );

        if (
            !Directory.Exists(
                uploadsFolder
            )
        )
        {
            Directory.CreateDirectory(
                uploadsFolder
            );
        }

        var uniqueFileName =

            Guid.NewGuid()
            .ToString()

            + Path.GetExtension(
                file.FileName
            );

        var filePath =

            Path.Combine(

                uploadsFolder,

                uniqueFileName
            );

        using (
            var stream =
            new FileStream(
                filePath,
                FileMode.Create
            )
        )
        {
            await file.CopyToAsync(
                stream
            );
        }

        var imageUrl =

            $"{Request.Scheme}://{Request.Host}/uploads/{uniqueFileName}";

        return Ok(new
        {
            imageUrl
        });
    }

    // =========================
    // ELIGIBLE INTERNSHIPS
    // =========================

    [Authorize(Roles = "student")]
    [HttpGet("eligible-internships")]

    public IActionResult GetEligibleInternships()
    {
        var userId = int.Parse(

            User.FindFirst(
                ClaimTypes.NameIdentifier
            )!.Value
        );

        var studentProfile =

            _context.StudentProfiles

            .FirstOrDefault(x =>
                x.UserId == userId
            );

        if (studentProfile == null)
        {
            return BadRequest(
                "Student profile not found"
            );
        }

        var internships =

            _context.Internships

            .Where(x =>

                x.IsActive &&

                x.Deadline > DateTime.Now &&

                studentProfile.Cgpa
                    >= x.MinimumCgpa &&

                studentProfile.Backlogs
                    <= x.MaximumBacklogs &&

                studentProfile.Department
                    == x.Department
            )

            .Select(x => new
            {
                x.Id,

                x.Title,

                x.Description,

                x.ImageUrl,

                x.MinimumCgpa,

                x.MaximumBacklogs,

                x.Department,

                x.Deadline
            })

            .ToList();

        return Ok(internships);
    }

    // =========================
    // APPLY INTERNSHIP
    // =========================

    [Authorize(Roles = "student")]
    [HttpPost("apply/{internshipId}")]

    public IActionResult ApplyInternship(
        int internshipId
    )
    {
        var userId = int.Parse(

            User.FindFirst(
                ClaimTypes.NameIdentifier
            )!.Value
        );

        var internship =

            _context.Internships

            .FirstOrDefault(x =>

                x.Id == internshipId &&

                x.IsActive &&

                x.Deadline > DateTime.Now
            );

        if (internship == null)
        {
            return BadRequest(
                "Internship not found"
            );
        }

        var studentProfile =

            _context.StudentProfiles

            .FirstOrDefault(x =>
                x.UserId == userId
            );

        if (studentProfile == null)
        {
            return BadRequest(
                "Student profile not found"
            );
        }

        bool isEligible =

            studentProfile.Cgpa
                >= internship.MinimumCgpa &&

            studentProfile.Backlogs
                <= internship.MaximumBacklogs &&

            studentProfile.Department
                == internship.Department;

        if (!isEligible)
        {
            return BadRequest(
                "You are not eligible"
            );
        }

        var existingApplication =

            _context.InternshipApplications

            .FirstOrDefault(x =>

                x.StudentId == userId &&

                x.InternshipId == internshipId
            );

        if (existingApplication != null)
        {
            return BadRequest(
                "Already applied"
            );
        }

        var application =
            new InternshipApplication
            {
                InternshipId =
                    internshipId,

                StudentId =
                    userId,

                Status =
                    "Pending"
            };

        _context.InternshipApplications
            .Add(application);

        _context.SaveChanges();

        return Ok(
            "Applied successfully"
        );
    }

    // =========================
    // MY APPLICATIONS
    // =========================

    [Authorize(Roles = "student")]
    [HttpGet("my-applications")]

    public IActionResult GetMyApplications()
    {
        var userId = int.Parse(

            User.FindFirst(
                ClaimTypes.NameIdentifier
            )!.Value
        );

        var applications =

            _context.InternshipApplications

            .Include(x => x.Internship)

            .Where(x =>
                x.StudentId == userId
            )

            .Select(x => new
            {
                id =
                    x.Id,

                internshipTitle =
                    x.Internship.Title,

                internshipDescription =
                    x.Internship.Description,

                status =
                    x.Status,

                appliedAt =
                    x.AppliedAt
            })

            .ToList();

        return Ok(applications);
    }

    // =========================
    // GET MATERIALS
    // =========================

    [Authorize(Roles = "student")]
    [HttpGet("materials")]

    public IActionResult GetMaterials()
    {
        var userId = int.Parse(

            User.FindFirst(
                ClaimTypes.NameIdentifier
            )!.Value
        );

        var acceptedInternshipIds =

            _context.InternshipApplications

            .Where(x =>

                x.StudentId == userId &&

                (
                    x.Status == "Accepted"
                )
            )

            .Select(x => x.InternshipId)

            .ToList();

        var materials =

            _context.StudyMaterials

            .Where(x =>

                acceptedInternshipIds
                .Contains(x.InternshipId)
            )

            .ToList();

        return Ok(materials);
    }

    // =========================
    // ACCEPTED INTERNSHIPS
    // =========================

    [Authorize(Roles = "student")]
    [HttpGet("accepted-internships")]

    public IActionResult
    GetAcceptedInternships()
    {
        var userIdClaim =

            User.FindFirst(
                ClaimTypes.NameIdentifier
            )?.Value;

        if (
            string.IsNullOrEmpty(
                userIdClaim
            )
        )
        {
            return Unauthorized();
        }

        int userId =
            int.Parse(userIdClaim);

        var internships =

            _context.InternshipApplications

            .Include(a => a.Internship)

            .Where(a =>

                a.StudentId == userId &&

                a.Status == "Accepted"
            )

            .Select(a => new
            {
                internshipId =
                    a.InternshipId,

                internshipTitle =
                    a.Internship.Title
            })

            .ToList();

        return Ok(internships);
    }

    // =========================
    // DOWNLOAD CERTIFICATE
    // =========================

    [Authorize(Roles = "student")]
    [HttpGet("certificate/{applicationId}")]

    public IActionResult
    DownloadCertificate(
        int applicationId
    )
    {
        var userId = int.Parse(

            User.FindFirst(
                ClaimTypes.NameIdentifier
            )!.Value
        );

        var application =

            _context.InternshipApplications

            .Include(x => x.Student)

            .Include(x => x.Internship)

            .FirstOrDefault(x =>

                x.Id == applicationId &&

                x.StudentId == userId &&

                x.Status == "Completed"
            );

        if (application == null)
        {
            return BadRequest(
                "Certificate not available"
            );
        }

        QuestPDF.Settings.License =
            LicenseType.Community;

        var pdf =

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);

                    page.Content()

                    .Column(column =>
                    {
                        column.Spacing(20);

                        column.Item()
                        .AlignCenter()

                        .Text(
                            "CERTIFICATE OF COMPLETION"
                        )

                        .FontSize(28)

                        .Bold();

                        column.Item()
                        .AlignCenter()

                        .Text(
                            "This certifies that"
                        )

                        .FontSize(18);

                        column.Item()
                        .AlignCenter()

                        .Text(
                            application.Student!.FullName
                        )

                        .FontSize(30)

                        .Bold();

                        column.Item()
                        .AlignCenter()

                        .Text(
                            "has successfully completed"
                        )

                        .FontSize(18);

                        column.Item()
                        .AlignCenter()

                        .Text(
                            application.Internship!.Title
                        )

                        .FontSize(24)

                        .Bold();

                        column.Item()
                        .AlignCenter()

                        .Text(
                            $"Issued on {DateTime.Now:dd MMM yyyy}"
                        )

                        .FontSize(16);
                    });
                });
            })

            .GeneratePdf();

        return File(

            pdf,

            "application/pdf",

            "certificate.pdf"
        );
    }
}