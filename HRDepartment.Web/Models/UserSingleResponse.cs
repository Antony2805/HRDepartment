namespace HRDepartment.Web.Models;

public class UserSingleResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public UserViewModel? Data { get; set; }
}
