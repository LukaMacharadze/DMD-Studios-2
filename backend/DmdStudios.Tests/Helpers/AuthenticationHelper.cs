using System.Net.Http.Headers;
using System.Net.Http.Json;
using DmdStudios.Application.DTOs.Auth;

namespace DmdStudios.Tests.Helpers;

public static class AuthenticationHelper
{
    public static async Task<AuthResponse> LoginAsync(
        HttpClient client,
        string email,
        string password = TestUsers.Password)
    {
        var request = new LoginRequest
        {
            Email = email,
            Password = password
        };

        using var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<AuthResponse>();

        return result ?? throw new InvalidOperationException(
            "Authentication response is empty.");
    }

    public static async Task<string> GetTokenAsync(
        HttpClient client,
        string email,
        string password = TestUsers.Password)
    {
        var result = await LoginAsync(
            client,
            email,
            password);

        return result.Token;
    }

    public static void SetAuthorization(
        HttpRequestMessage request,
        string token)
    {
        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                token);
    }
}