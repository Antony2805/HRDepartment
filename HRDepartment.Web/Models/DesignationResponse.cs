namespace HRDepartment.Web.Models;

public class DesignationResponse
{
    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public List<DesignationViewModel> Data { get; set; } = new();
}