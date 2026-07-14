namespace HRDepartment.Web.Models;

public class DesignationSingleResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public DesignationViewModel? Data { get; set; }
}