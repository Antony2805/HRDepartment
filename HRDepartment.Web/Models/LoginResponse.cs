using Newtonsoft.Json;

namespace HRDepartment.Web.Models;

public class LoginResponse
{
    [JsonProperty("success")]
    public bool Success { get; set; }

    [JsonProperty("message")]
    public string Message { get; set; } = string.Empty;

    [JsonProperty("token")]
    public string Token { get; set; } = string.Empty;

    [JsonProperty("expiration")]
    public DateTime Expiration { get; set; }
}