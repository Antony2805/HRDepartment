namespace HRDepartment.Web.Models;

public class EmployeeResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = "";

    public List<EmployeeViewModel> Data { get; set; }
        = new();
}