using System.ComponentModel.DataAnnotations;

namespace HRDepartment.Web.Models;

public class ChangePasswordViewModel
{
    public int UserId { get; set; }

    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    public string NewPassword { get; set; } = string.Empty;

    [Required]
    [Compare("NewPassword")]
    public string ConfirmPassword { get; set; } = string.Empty;
}