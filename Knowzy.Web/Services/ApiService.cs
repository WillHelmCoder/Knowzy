using System.Net.Http.Headers;
using System.Net.Http.Json;
using Blazored.LocalStorage;
using Knowzy.Domain.DTOs;

namespace Knowzy.Web.Services;

/// <summary>
/// API service for backend communication.
/// Marked as partial to allow integrations (GitHub OAuth, etc.) to add methods.
/// </summary>
public partial class ApiService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _localStorage;

    public ApiService(HttpClient http, ILocalStorageService localStorage)
    {
        _http = http;
        _localStorage = localStorage;
    }

    public async Task<AuthResponse> LoginAsync(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", new LoginRequest(email, password));
        var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
        return result ?? new AuthResponse(false, Message: "Unknown error");
    }

    public async Task<AuthResponse> RegisterAsync(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", new RegisterRequest(email, password));
        var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
        return result ?? new AuthResponse(false, Message: "Unknown error");
    }

    public async Task<AuthResponse> RefreshTokenAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("authToken");
        var refreshToken = await _localStorage.GetItemAsync<string>("refreshToken");

        if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(refreshToken))
        {
            return new AuthResponse(false, Message: "No tokens available");
        }

        var response = await _http.PostAsJsonAsync("api/auth/refresh", new RefreshTokenRequest(token, refreshToken));
        var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
        return result ?? new AuthResponse(false, Message: "Unknown error");
    }

    public async Task LogoutAsync()
    {
        await SetAuthHeaderAsync();
        await _http.PostAsync("api/auth/logout", null);
        await _localStorage.RemoveItemAsync("authToken");
        await _localStorage.RemoveItemAsync("refreshToken");
    }

    public async Task<UserInfo?> GetCurrentUserAsync()
    {
        await SetAuthHeaderAsync();
        try
        {
            return await _http.GetFromJsonAsync<UserInfo>("api/auth/me");
        }
        catch
        {
            return null;
        }
    }

    private async Task SetAuthHeaderAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("authToken");
        if (!string.IsNullOrEmpty(token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    // ===== ADMIN =====

    public async Task<List<UserInfo>> GetUsersAsync()
    {
        await SetAuthHeaderAsync();
        return await _http.GetFromJsonAsync<List<UserInfo>>("api/admin/users") ?? new();
    }

    // XipeLib:Methods
}
