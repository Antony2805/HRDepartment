using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace HRDepartment.Web.Services;

public class ApiService
{
    private readonly IHttpClientFactory _factory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ApiService(
        IHttpClientFactory factory,
        IHttpContextAccessor httpContextAccessor)
    {
        _factory = factory;
        _httpContextAccessor = httpContextAccessor;
    }

    // ==========================================
    // POST
    // ==========================================

    public async Task<string> PostAsync(string url, object model)
    {
        var client = _factory.CreateClient("HRAPI");

        // Add JWT only for APIs other than Login
        if (!url.Equals("api/Auth/login", StringComparison.OrdinalIgnoreCase))
        {
            var token = _httpContextAccessor.HttpContext?
                .Session.GetString("JWToken");

            if (!string.IsNullOrWhiteSpace(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        var json = JsonConvert.SerializeObject(model);

        var content = new StringContent(
            json,
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync(url, content);

        var result = await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();

        return result;
    }

    // ==========================================
    // GET
    // ==========================================

    public async Task<T?> GetAsync<T>(string url)
    {
        var client = _factory.CreateClient("HRAPI");

        var token = _httpContextAccessor.HttpContext?
            .Session.GetString("JWToken");

        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await client.GetAsync(url);

        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"API Error ({(int)response.StatusCode}) : {json}");
        }

        return JsonConvert.DeserializeObject<T>(json);
    }

    public async Task<string> PutAsync(string url, object model)
    {
        var client = _factory.CreateClient("HRAPI");

        var token = _httpContextAccessor.HttpContext?
            .Session.GetString("JWToken");

        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        var json = JsonConvert.SerializeObject(model);

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PutAsync(url, content);

        var result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(result);
        }

        return result;
    }

    public async Task<string> DeleteAsync(string url)
    {
        var client = _factory.CreateClient("HRAPI");

        var token = _httpContextAccessor.HttpContext?
            .Session.GetString("JWToken");

        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await client.DeleteAsync(url);

        //response.EnsureSuccessStatusCode();

        //return await response.Content.ReadAsStringAsync();

        var result = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(result);
        }

        return result;
    }
}