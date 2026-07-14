namespace HRDepartment.Web.Models;

public class UserResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public List<UserViewModel> Data { get; set; } = new();
}