using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;

using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.FileProviders;

using System.Text;
using QuestPDF.Infrastructure;

using InternshipHub.API.Data;
using InternshipHub.API.Services;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddScoped<EmailService>();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(

        "Bearer",

        new OpenApiSecurityScheme
        {
            Name = "Authorization",

            Type = SecuritySchemeType.Http,

            Scheme = "bearer",

            BearerFormat = "JWT",

            In = ParameterLocation.Header,

            Description = "Enter JWT Token"
        });

    options.AddSecurityRequirement(

        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference =
                        new OpenApiReference
                        {
                            Type =
                                ReferenceType.SecurityScheme,

                            Id = "Bearer"
                        }
                },

                Array.Empty<string>()
            }
        });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var connectionString =

        builder.Configuration
        .GetConnectionString(
            "DefaultConnection"
        );

    options.UseMySql(

        connectionString,

        ServerVersion.AutoDetect(
            connectionString
        )
    );
});

builder.Services.AddAuthentication(

    JwtBearerDefaults
    .AuthenticationScheme

)

.AddJwtBearer(options =>
{
    var key =

        Encoding.UTF8.GetBytes(

            builder.Configuration["Jwt:Key"]!
        );

    options.TokenValidationParameters =

        new TokenValidationParameters
        {
            ValidateIssuer = true,

            ValidateAudience = true,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,

            ValidIssuer =
                builder.Configuration["Jwt:Issuer"],

            ValidAudience =
                builder.Configuration["Jwt:Audience"],

            IssuerSigningKey =
                new SymmetricSecurityKey(key)
        };
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(

        "AllowAngular",

        policy =>
        {
            policy
            .AllowAnyOrigin()

            .AllowAnyHeader()

            .AllowAnyMethod();
        });
});

builder.Services.AddScoped<JwtService>();
QuestPDF.Settings.License =
    LicenseType.Community;

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthentication();

// NORMAL STATIC FILES

app.UseStaticFiles();

// UPLOADS FOLDER STATIC FILES

app.UseStaticFiles(

    new StaticFileOptions
    {
        FileProvider =

            new PhysicalFileProvider(

                Path.Combine(

                    Directory
                    .GetCurrentDirectory(),

                    "wwwroot",

                    "uploads"
                )
            ),

        RequestPath =
            "/uploads"
    });

app.UseAuthorization();

app.MapControllers();

app.Run();