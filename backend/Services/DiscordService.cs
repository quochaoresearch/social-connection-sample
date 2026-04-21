using System.Net.Http.Headers;
using System.Text.Json;

namespace backend.Services;

public class DiscordSettings
{
    public required string ClientId { get; set; }
    public required string ClientSecret { get; set; }
    public required string BotToken { get; set; }
    public required string RedirectUri { get; set; }
    public required string GuildId { get; set; }
}

public class DiscordTokenResponse
{
    public string access_token { get; set; } = "";
    public string? refresh_token { get; set; }
    public string token_type { get; set; } = "";
}

public class DiscordUserInfo
{
    public string id { get; set; } = "";
    public string username { get; set; } = "";
    public string? avatar { get; set; }
}

public class DiscordService(HttpClient httpClient, DiscordSettings settings)
{
    private const string BaseUrl = "https://discord.com/api/v10";

    public string GetAuthUrl()
    {
        var scopes = "identify guilds.join";
        return $"https://discord.com/oauth2/authorize" +
               $"?client_id={settings.ClientId}" +
               $"&redirect_uri={Uri.EscapeDataString(settings.RedirectUri)}" +
               $"&response_type=code" +
               $"&scope={Uri.EscapeDataString(scopes)}";
    }

    public async Task<DiscordTokenResponse> ExchangeCodeAsync(string code)
    {
        var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = settings.ClientId,
            ["client_secret"] = settings.ClientSecret,
            ["grant_type"] = "authorization_code",
            ["code"] = code,
            ["redirect_uri"] = settings.RedirectUri,
        });

        var response = await httpClient.PostAsync($"{BaseUrl}/oauth2/token", content);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<DiscordTokenResponse>())!;
    }

    public async Task<DiscordUserInfo> GetUserInfoAsync(string accessToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/users/@me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<DiscordUserInfo>())!;
    }

    public async Task AddUserToGuildAsync(string discordUserId, string accessToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Put,
            $"{BaseUrl}/guilds/{settings.GuildId}/members/{discordUserId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bot", settings.BotToken);
        request.Content = JsonContent.Create(new { access_token = accessToken });

        var response = await httpClient.SendAsync(request);
        // 201 = added, 204 = already a member — both are success
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Failed to add user to guild: {response.StatusCode} {body}");
        }
    }
}
