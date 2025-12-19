using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Authentication;
using SAF.Application.DTOs;

namespace SAF.Web.Services;

public class ApiService(HttpClient httpClient, IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
{
    private readonly string _baseUrl = configuration["ApiSettings:BaseUrl"]!;

    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
    {
        var response = await httpClient.PostAsJsonAsync($"{_baseUrl}auth/login", dto);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        }
        return null;
    }

    public async Task<T?> GetAsync<T>(string endpoint)
    {
        await AddAuthorizationHeader();
        var response = await httpClient.GetAsync($"{_baseUrl}{endpoint}");
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<T>();
        }
        Console.WriteLine($"API Error: {response.StatusCode} - {endpoint}");
        return default;
    }

    private async Task AddAuthorizationHeader()
    {
        var context = httpContextAccessor.HttpContext;
        if (context != null)
        {
            var token = await context.GetTokenAsync("access_token");
            if (!string.IsNullOrEmpty(token))
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
        }
    }
}
