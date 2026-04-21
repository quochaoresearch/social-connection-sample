using System.Text.Json.Serialization;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace backend.Services;

public class TelegramSettings
{
    public required string BotToken { get; set; }
    public required string ClientId { get; set; }
    public required string ChatId { get; set; }
}

public class TelegramUserInfo
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Username { get; set; }
    public string? PhotoUrl { get; set; }
}

public class TelegramService(HttpClient httpClient, TelegramSettings settings)
{
    private const string BotApiBase = "https://api.telegram.org";
    private const string OidcIssuer = "https://oauth.telegram.org";

    private static readonly ConfigurationManager<OpenIdConnectConfiguration> ConfigManager = new(
        $"{OidcIssuer}/.well-known/openid-configuration",
        new OpenIdConnectConfigurationRetriever(),
        new HttpDocumentRetriever());

    public async Task<TelegramUserInfo?> ValidateIdTokenAsync(string idToken)
    {
        var config = await ConfigManager.GetConfigurationAsync();

        var validationParams = new TokenValidationParameters
        {
            ValidIssuer = OidcIssuer,
            ValidAudience = settings.ClientId,
            IssuerSigningKeys = config.SigningKeys,
            ValidateLifetime = true,
        };

        var handler = new JsonWebTokenHandler();
        var result = await handler.ValidateTokenAsync(idToken, validationParams);

        if (!result.IsValid) return null;

        var claims = result.Claims;
        return new TelegramUserInfo
        {
            Id = claims.TryGetValue("id", out var id) ? id.ToString()! : "",
            Name = claims.TryGetValue("name", out var name) ? name.ToString()! : "",
            Username = claims.TryGetValue("preferred_username", out var username) ? username.ToString() : null,
            PhotoUrl = claims.TryGetValue("picture", out var picture) ? picture.ToString() : null,
        };
    }

    public async Task<string> CreateInviteLinkAsync()
    {
        var response = await httpClient.PostAsJsonAsync(
            $"{BotApiBase}/bot{settings.BotToken}/createChatInviteLink",
            new { chat_id = settings.ChatId, member_limit = 1 });

        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<TelegramApiResponse<InviteLinkResult>>();
        return result!.Result.InviteLink;
    }

    public async Task<bool> CheckMembershipAsync(string telegramUserId)
    {
        var response = await httpClient.GetAsync(
            $"{BotApiBase}/bot{settings.BotToken}/getChatMember?chat_id={settings.ChatId}&user_id={telegramUserId}");

        if (!response.IsSuccessStatusCode) return false;

        var result = await response.Content.ReadFromJsonAsync<TelegramApiResponse<ChatMemberResult>>();
        var status = result?.Result.Status;
        return status is "member" or "administrator" or "creator";
    }
}

public class TelegramApiResponse<T>
{
    [JsonPropertyName("ok")]
    public bool Ok { get; set; }

    [JsonPropertyName("result")]
    public T Result { get; set; } = default!;
}

public class InviteLinkResult
{
    [JsonPropertyName("invite_link")]
    public string InviteLink { get; set; } = "";
}

public class ChatMemberResult
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = "";
}
