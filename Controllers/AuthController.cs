using InternshipHub.API.Data;
using InternshipHub.API.DTOs;
using InternshipHub.API.Models;
using Microsoft.AspNetCore.Mvc;
using InternshipHub.API.Services;

namespace InternshipHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]

public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    private readonly JwtService _jwtService;

    private readonly EmailService _emailService;

    public AuthController(

        ApplicationDbContext context,

        JwtService jwtService,

        EmailService emailService

    )
    {
        _context = context;

        _jwtService = jwtService;

        _emailService = emailService;
    }

    // REGISTER WITH OTP

    [HttpPost("register")]

    public async Task<IActionResult>
    Register(RegisterDto dto)
    {
        var existingUser =
            _context.Users
            .FirstOrDefault(

                x => x.Email == dto.Email
            );

        if (existingUser != null)
        {
            return BadRequest(new
            {
                message =
                "Email already exists"
            });
        }

        // GENERATE OTP

        var otp =
            new Random()
            .Next(100000, 999999)
            .ToString();

        var user = new User
        {
            FullName = dto.FullName,

            Email = dto.Email,

            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.Password
                ),

            Role = "student",

            Otp = otp,

            // OTP EXPIRY

            OtpExpiry =
                DateTime.UtcNow
                .AddMinutes(5),

            EmailVerified = false
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        // SEND EMAIL

        await _emailService.SendEmail(

            dto.Email,

            "OTP Verification",

            $"Your OTP is: {otp}"
        );

        return Ok(new
        {
            message =
            "OTP sent successfully"
        });
    }

    // VERIFY OTP

    [HttpPost("verify-otp")]

    public async Task<IActionResult>
    VerifyOtp(VerifyOtpDto dto)
    {
        var user =
            _context.Users
            .FirstOrDefault(

                x => x.Email == dto.Email
            );

        if (user == null)
        {
            return BadRequest(new
            {
                message =
                "User not found"
            });
        }

        // OTP EXPIRED

        if (

            user.OtpExpiry <

            DateTime.UtcNow
        )
        {
            return BadRequest(new
            {
                message =
                "OTP expired"
            });
        }

        // INVALID OTP

        if (user.Otp != dto.Otp)
        {
            return BadRequest(new
            {
                message =
                "Invalid OTP"
            });
        }

        // VERIFY EMAIL

        user.EmailVerified = true;

        user.Otp = null;

        user.OtpExpiry = null;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message =
            "Email verified successfully"
        });
    }

    // LOGIN

    [HttpPost("login")]

    public IActionResult Login(LoginDto dto)
    {
        var user = _context.Users
            .FirstOrDefault(

                x => x.Email == dto.Email
            );

        if (user == null)
        {
            return BadRequest(new
            {
                message =
                "Invalid email"
            });
        }

        bool isPasswordValid =

            BCrypt.Net.BCrypt.Verify(

                dto.Password,

                user.PasswordHash
            );

        if (!isPasswordValid)
        {
            return BadRequest(new
            {
                message =
                "Invalid password"
            });
        }

        // CHECK EMAIL VERIFIED

       if (

    user.Role == "student" &&

    !user.EmailVerified
)
{
    return BadRequest(new
    {
        message =
        "Please verify your email first"
    });
}

        var token =
            _jwtService.GenerateToken(user);

        return Ok(new
        {
            token = token,

            role = user.Role
        });
    }
}