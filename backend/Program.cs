using backend.Data;
using backend.Models;
using backend.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var discordSettings = new DiscordSettings
{
    ClientId = builder.Configuration["Discord:ClientId"]!,
    ClientSecret = builder.Configuration["Discord:ClientSecret"]!,
    BotToken = builder.Configuration["Discord:BotToken"]!,
    RedirectUri = builder.Configuration["Discord:RedirectUri"]!,
    GuildId = builder.Configuration["Discord:GuildId"]!,
};

var telegramSettings = new TelegramSettings
{
    BotToken = builder.Configuration["Telegram:BotToken"]!,
    ClientId = builder.Configuration["Telegram:ClientId"]!,
    ChatId = builder.Configuration["Telegram:ChatId"]!,
};

builder.Services.AddSingleton(discordSettings);
builder.Services.AddSingleton(telegramSettings);
builder.Services.AddHttpClient<DiscordService>();
builder.Services.AddHttpClient<TelegramService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(
                    "http://localhost:5173",
                    "https://97gw3ftj-5173.asse.devtunnels.ms")
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

app.UseCors();

app.MapGet("/api/discord/auth-url", (DiscordService discord) =>
    Results.Ok(new { url = discord.GetAuthUrl() }));

app.MapPost("/api/discord/callback", async (CallbackRequest request, DiscordService discord, AppDbContext db) =>
{
    var token = await discord.ExchangeCodeAsync(request.Code);
    var userInfo = await discord.GetUserInfoAsync(token.access_token);

    var existing = await db.DiscordUsers.FirstOrDefaultAsync(u => u.DiscordId == userInfo.id);
    if (existing != null)
    {
        existing.Username = userInfo.username;
        existing.Avatar = userInfo.avatar;
        existing.AccessToken = token.access_token;
        existing.RefreshToken = token.refresh_token;
    }
    else
    {
        existing = new DiscordUser
        {
            DiscordId = userInfo.id,
            Username = userInfo.username,
            Avatar = userInfo.avatar,
            AccessToken = token.access_token,
            RefreshToken = token.refresh_token,
        };
        db.DiscordUsers.Add(existing);
    }

    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        existing.DiscordId,
        existing.Username,
        existing.Avatar,
    });
});

app.MapGet("/api/discord/user/{discordId}", async (string discordId, AppDbContext db) =>
{
    var user = await db.DiscordUsers.FirstOrDefaultAsync(u => u.DiscordId == discordId);
    return user is null
        ? Results.NotFound()
        : Results.Ok(new { user.DiscordId, user.Username, user.Avatar });
});

app.MapPost("/api/discord/join-channel", async (JoinRequest request, DiscordService discord, AppDbContext db) =>
{
    var user = await db.DiscordUsers.FirstOrDefaultAsync(u => u.DiscordId == request.DiscordId);
    if (user is null)
        return Results.NotFound(new { error = "User not connected. Connect Discord first." });

    await discord.AddUserToGuildAsync(user.DiscordId, user.AccessToken);
    return Results.Ok(new { message = "Joined guild successfully." });
});

// Telegram endpoints

app.MapGet("/api/telegram/client-id", (TelegramSettings settings) =>
    Results.Ok(new { clientId = settings.ClientId }));

app.MapPost("/api/telegram/callback", async (TelegramTokenRequest request, TelegramService telegram, AppDbContext db) =>
{
    var userInfo = await telegram.ValidateIdTokenAsync(request.IdToken);
    if (userInfo is null)
        return Results.BadRequest(new { error = "Invalid Telegram login token." });

    var existing = await db.TelegramUsers.FirstOrDefaultAsync(u => u.TelegramId == userInfo.Id);
    if (existing != null)
    {
        existing.FirstName = userInfo.Name;
        existing.Username = userInfo.Username;
        existing.PhotoUrl = userInfo.PhotoUrl;
    }
    else
    {
        existing = new TelegramUser
        {
            TelegramId = userInfo.Id,
            FirstName = userInfo.Name,
            Username = userInfo.Username,
            PhotoUrl = userInfo.PhotoUrl,
            AuthDate = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
        };
        db.TelegramUsers.Add(existing);
    }

    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        existing.TelegramId,
        existing.FirstName,
        existing.Username,
        existing.PhotoUrl,
    });
});

app.MapPost("/api/telegram/join-channel", async (TelegramJoinRequest request, TelegramService telegram, AppDbContext db) =>
{
    var user = await db.TelegramUsers.FirstOrDefaultAsync(u => u.TelegramId == request.TelegramId);
    if (user is null)
        return Results.NotFound(new { error = "User not connected. Connect Telegram first." });

    var isMember = await telegram.CheckMembershipAsync(user.TelegramId);
    if (isMember)
        return Results.Ok(new { message = "Already a member!", inviteLink = (string?)null });

    var inviteLink = await telegram.CreateInviteLinkAsync();
    return Results.Ok(new { message = "Use the invite link to join.", inviteLink });
});

app.Run();

record CallbackRequest(string Code);
record JoinRequest(string DiscordId);
record TelegramTokenRequest(string IdToken);
record TelegramJoinRequest(string TelegramId);
