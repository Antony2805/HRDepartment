using Microsoft.AspNetCore.Http;

namespace HRDepartment.API.DTOs;

public class UploadEmployeePhotoDto
{
    public int EmployeeId { get; set; }

    public IFormFile Photo { get; set; } = null!;
}