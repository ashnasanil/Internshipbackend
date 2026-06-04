using Microsoft.AspNetCore.Http;

namespace InternshipHub.API.DTOs;

public class UploadProfileImageDto
{
    public IFormFile? File { get; set; }
}