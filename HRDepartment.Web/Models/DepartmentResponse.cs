namespace HRDepartment.Web.Models;

public class DepartmentResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public List<DepartmentViewModel> Data { get; set; } = new();
}