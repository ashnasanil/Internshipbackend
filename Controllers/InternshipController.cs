using InternshipHub.API.Data;
using InternshipHub.API.DTOs;
using InternshipHub.API.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace InternshipHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]

public class InternshipController
: ControllerBase
{
    private readonly ApplicationDbContext _context;

    public InternshipController(
        ApplicationDbContext context
    )
    {
        _context = context;
    }

    // CREATE

    [Authorize(Roles = "admin")]
    [HttpPost]

    public IActionResult CreateInternship(
        CreateInternshipDto dto
    )
    {
        var userId = int.Parse(

            User.FindFirst(
                ClaimTypes.NameIdentifier
            )!.Value
        );

        var internship =
            new Internship
            {
                Title = dto.Title,

                Description =
                    dto.Description,

                ImageUrl =
                    dto.ImageUrl,

                MinimumCgpa =
                    dto.MinimumCgpa,

                MaximumBacklogs =
                    dto.MaximumBacklogs,

                Department =
                    dto.Department,

                Deadline =
                    dto.Deadline,

                MaxApplicants =
                    dto.MaxApplicants,

                CreatedBy = userId
            };

        _context.Internships
        .Add(internship);

        _context.SaveChanges();

        return Ok(
            "Internship created successfully"
        );
    }

    // GET

    [HttpGet]

    public IActionResult GetInternships()
    {
        var internships =

            _context.Internships

            .ToList();

        return Ok(internships);
    }

    // UPDATE

    [Authorize(Roles = "admin")]
    [HttpPut("{id}")]

    public IActionResult UpdateInternship(

        int id,

        CreateInternshipDto dto
    )
    {
        var internship =

            _context.Internships
            .FirstOrDefault(
                x => x.Id == id
            );

        if (internship == null)
        {
            return NotFound(
                "Internship not found"
            );
        }

        internship.Title =
            dto.Title;

        internship.Description =
            dto.Description;

        internship.ImageUrl =
            dto.ImageUrl;

        internship.MinimumCgpa =
            dto.MinimumCgpa;

        internship.MaximumBacklogs =
            dto.MaximumBacklogs;

        internship.Department =
            dto.Department;

        internship.Deadline =
            dto.Deadline;

        internship.MaxApplicants =
            dto.MaxApplicants;

        _context.SaveChanges();

        return Ok(
            "Internship updated successfully"
        );
    }

    // DELETE

    [Authorize(Roles = "admin")]
    [HttpDelete("{id}")]

    public IActionResult DeleteInternship(
        int id
    )
    {
        var internship =

            _context.Internships
            .FirstOrDefault(
                x => x.Id == id
            );

        if (internship == null)
        {
            return NotFound(
                "Internship not found"
            );
        }

        _context.Internships
        .Remove(internship);

        _context.SaveChanges();

        return Ok(
            "Internship deleted successfully"
        );
    }
}