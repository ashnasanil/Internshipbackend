using InternshipHub.API.Data;
using InternshipHub.API.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;
using InternshipHub.API.DTOs;

namespace InternshipHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]

public class AdminController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    private readonly EmailService _emailService;

    public AdminController(
        ApplicationDbContext context,
        EmailService emailService)
    {
        _context = context;

        _emailService = emailService;
    }

    // =========================
    // VIEW APPLICATIONS
    // =========================

    [Authorize(Roles = "admin")]
    [HttpGet("applications")]

    public IActionResult GetApplications()
    {
        var applications = _context
            .InternshipApplications

            .AsNoTracking()

            .Include(x => x.Student)

            .Include(x => x.Internship)

            .Select(x => new
            {
                x.Id,

                StudentName =
                    x.Student!.FullName,

                StudentEmail =
                    x.Student.Email,

                InternshipTitle =
                    x.Internship!.Title,

                x.Status,

                x.AppliedAt
            })

            .ToList();

        return Ok(applications);
    }

    // =========================
    // ACCEPT APPLICATION
    // =========================

    [Authorize(Roles = "admin")]
    [HttpPut("accept/{applicationId}")]

    public async Task<IActionResult>
    AcceptApplication(int applicationId)
    {
        var application = _context
            .InternshipApplications

            .Include(x => x.Student)

            .Include(x => x.Internship)

            .FirstOrDefault(x =>
                x.Id == applicationId);

        if (application == null)
        {
            return NotFound(new
            {
                Message =
                    "Application not found"
            });
        }

        application.Status = "Accepted";

        _context.SaveChanges();

        _context.ChangeTracker.Clear();

        // SEND EMAIL

        if (application.Student != null)
        {
            await _emailService.SendEmail(

                application.Student.Email,

                "Internship Application Accepted",

                $@"
                <h2>Congratulations!</h2>

                <p>
                    Your application for
                    <b>
                        {application.Internship!.Title}
                    </b>
                    has been accepted.
                </p>

                <p>
                    InternshipHub Team
                </p>
                "
            );
        }

        return Ok(new
        {
            Message =
                "Application accepted"
        });
    }

    // =========================
    // REJECT APPLICATION
    // =========================

    [Authorize(Roles = "admin")]
    [HttpPut("reject/{applicationId}")]

    public async Task<IActionResult>
    RejectApplication(int applicationId)
    {
        var application = _context
            .InternshipApplications

            .Include(x => x.Student)

            .Include(x => x.Internship)

            .FirstOrDefault(x =>
                x.Id == applicationId);

        if (application == null)
        {
            return NotFound(new
            {
                Message =
                    "Application not found"
            });
        }

        application.Status = "Rejected";

        _context.SaveChanges();

        _context.ChangeTracker.Clear();

        // SEND EMAIL

        if (application.Student != null)
        {
            await _emailService.SendEmail(

                application.Student.Email,

                "Internship Application Rejected",

                $@"
                <h2>Application Update</h2>

                <p>
                    Your application for
                    <b>
                        {application.Internship!.Title}
                    </b>
                    was rejected.
                </p>

                <p>
                    InternshipHub Team
                </p>
                "
            );
        }


        return Ok(new
        {
            Message =
                "Application rejected"
        });
    }
    // =========================
// COMPLETE INTERNSHIP
// =========================

[Authorize(Roles = "admin")]
[HttpPut("complete/{applicationId}")]

public async Task<IActionResult>
CompleteInternship(int applicationId)
{
    var application = _context
        .InternshipApplications

        .Include(x => x.Student)

        .Include(x => x.Internship)

        .FirstOrDefault(x =>
            x.Id == applicationId);

    if (application == null)
    {
        return NotFound(new
        {
            Message =
                "Application not found"
        });
    }

    application.Status =
        "Completed";

    _context.SaveChanges();

    _context.ChangeTracker.Clear();

    // SEND EMAIL

    if (application.Student != null)
    {
        await _emailService.SendEmail(

            application.Student.Email,

            "Internship Completed",

            $@"
            <h2>Congratulations!</h2>

            <p>
                You have successfully completed
                <b>
                    {application.Internship!.Title}
                </b>
            </p>

            <p>
                Your certificate will now be available.
            </p>

            <p>
                InternshipHub Team
            </p>
            "
        );
    }

    return Ok(new
    {
        Message =
            "Internship marked as completed"
    });
}

    // =========================
    // ADD MATERIAL
    // =========================

    [Authorize(Roles = "admin")]
    [HttpPost("materials")]

    public IActionResult AddMaterial(
        CreateMaterialDto dto)
    {
        var userId = int.Parse(

            User.FindFirst(
                ClaimTypes.NameIdentifier)!
            .Value
        );

        var material =
            new Models.StudyMaterial
            {
                Title =
                    dto.Title,

                Description =
                    dto.Description,

                FileUrl =
                    dto.FileUrl,

                UploadedBy =
                    userId,

                InternshipId =
                    dto.InternshipId
            };

        _context.StudyMaterials
            .Add(material);

        _context.SaveChanges();

        return Ok(new
        {
            Message =
                "Study material uploaded"
        });
    }

    // =========================
    // OPEN FEEDBACK
    // =========================

    [Authorize(Roles = "admin")]
    [HttpPut("feedback/open")]

    public IActionResult OpenFeedback()
    {
        var settings =
            _context.FeedbackSettings
            .FirstOrDefault();

        if (settings == null)
        {
            settings =
                new Models.FeedbackSettings
                {
                    IsFeedbackOpen = true
                };

            _context.FeedbackSettings
                .Add(settings);
        }

        else
        {
            settings.IsFeedbackOpen =
                true;
        }

        _context.SaveChanges();

        return Ok(new
        {
            Message =
                "Feedback opened"
        });
    }

    // =========================
    // CLOSE FEEDBACK
    // =========================

    [Authorize(Roles = "admin")]
    [HttpPut("feedback/close")]

    public IActionResult CloseFeedback()
    {
        var settings =
            _context.FeedbackSettings
            .FirstOrDefault();

        if (settings == null)
        {
            return BadRequest(new
            {
                Message =
                    "Feedback settings not found"
            });
        }

        settings.IsFeedbackOpen =
            false;

        _context.SaveChanges();

        return Ok(new
        {
            Message =
                "Feedback closed"
        });
    }

    // =========================
    // GET FEEDBACKS
    // =========================

    [Authorize(Roles = "admin")]
    [HttpGet("feedbacks")]

    public IActionResult GetFeedbacks()
    {
        var feedbacks =
            _context.Feedbacks

            .Include(x => x.Student)

            .Include(x => x.Internship)

            .Select(x => new
            {
                x.Id,

                InternshipTitle =
                    x.Internship!.Title,

                StudentName =

                    x.IsAnonymous

                    ?

                    "Anonymous Student"

                    :

                    x.Student!.FullName,

                x.Message,

                x.Rating,

                x.IsAnonymous,

                x.CreatedAt
            })

            .OrderByDescending(x =>
                x.CreatedAt
            )

            .ToList();

        return Ok(feedbacks);
    }

    // =========================
    // DASHBOARD STATS
    // =========================

    [Authorize(Roles = "admin")]
    [HttpGet("dashboard-stats")]

    public IActionResult GetDashboardStats()
    {
        var totalStudents =
            _context.Users
            .Count(x => x.Role == "student");

        var totalInternships =
            _context.Internships
            .Count();

        var totalApplications =
            _context.InternshipApplications
            .Count();

        var acceptedApplications =
            _context.InternshipApplications
            .Count(x =>
                x.Status == "Accepted"
            );

        return Ok(new
        {
            totalStudents,
            totalInternships,
            totalApplications,
            acceptedApplications
        });
    }
}