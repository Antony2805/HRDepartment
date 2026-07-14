using System.ComponentModel.DataAnnotations;

namespace HRDepartment.Web.Models;

public class UserViewModel
{
    public int UserId { get; set; }

    [Required]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public string Password { get; set; } = string.Empty;
}
