using System.Text.Json;
using System.Text;

namespace YourCFOApp.Client.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private bool _isAuthenticated = false;
    private string _userName = "";

    public AuthService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public bool IsAuthenticated => _isAuthenticated;
    public string UserName => _userName;

    public event Action? AuthenticationStateChanged;

    public async Task<bool> CheckAuthenticationAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/auth/me");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var userData = JsonSerializer.Deserialize<UserInfo>(json, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
                
                if (userData?.Employee != null)
                {
                    _isAuthenticated = true;
                    _userName = userData.Employee.Name;
                    AuthenticationStateChanged?.Invoke();
                    return true;
                }
            }
        }
        catch
        {
            // If auth check fails, user is not authenticated
        }

        _isAuthenticated = false;
        _userName = "";
        AuthenticationStateChanged?.Invoke();
        return false;
    }

    public async Task<bool> LoginAsync(string phoneNumber)
    {
        try
        {
            var loginData = new { PhoneNumber = phoneNumber };
            var json = JsonSerializer.Serialize(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("/api/auth/login", content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var loginResult = JsonSerializer.Deserialize<LoginResult>(responseJson, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                if (loginResult?.Employee != null)
                {
                    _isAuthenticated = true;
                    _userName = loginResult.Employee.Name;
                    AuthenticationStateChanged?.Invoke();
                    return true;
                }
            }
        }
        catch
        {
            // Login failed
        }

        return false;
    }

    public async Task LogoutAsync()
    {
        try
        {
            await _httpClient.PostAsync("/api/auth/logout", null);
        }
        catch
        {
            // Even if logout request fails, clear local state
        }

        _isAuthenticated = false;
        _userName = "";
        AuthenticationStateChanged?.Invoke();
    }

    public class UserInfo
    {
        public EmployeeInfo? Employee { get; set; }
    }

    public class LoginResult
    {
        public EmployeeInfo? Employee { get; set; }
    }

    public class EmployeeInfo
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string Department { get; set; } = "";
        public string? Designation { get; set; }
        public bool IsActive { get; set; }
    }
}