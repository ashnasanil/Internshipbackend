using InternshipHub.API.Models;
using Microsoft.EntityFrameworkCore;

namespace InternshipHub.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {

    }

    public DbSet<User> Users { get; set; }

    public DbSet<StudentProfile> StudentProfiles { get; set; }

    public DbSet<Internship> Internships { get; set; }
    public DbSet<InternshipApplication>
    InternshipApplications { get; set; }
    public DbSet<StudyMaterial> StudyMaterials { get; set; }
    public DbSet<Feedback> Feedbacks { get; set; }

public DbSet<FeedbackSettings>
    FeedbackSettings { get; set; }
}