# Session Summary — Social Connect

## What was built

Fullstack app for Discord OAuth2 connect and guild join.

### Backend (.NET 10 Minimal API, EF Core, PostgreSQL)

Port: **5287**

| Method | Route                           | Description                                                    |
| ------ | ------------------------------- | -------------------------------------------------------------- |
| GET    | `/api/discord/auth-url`         | Returns Discord OAuth2 URL (scopes: `identify`, `guilds.join`) |
| POST   | `/api/discord/callback`         | Exchanges code → token → fetches user info → stores in DB      |
| GET    | `/api/discord/user/{discordId}` | Lookup stored user                                             |
| POST   | `/api/discord/join-channel`     | Adds user to guild via Discord API                             |

Key files:

- `backend/Program.cs` — all endpoints
- `backend/Services/DiscordService.cs` — Discord API calls (token exchange, user info, guild join)
- `backend/Models/DiscordUser.cs` — entity (Id, DiscordId, Username, Avatar, AccessToken, RefreshToken, ConnectedAt)
- `backend/Data/AppDbContext.cs` — EF Core context, `discord_users` table

### Frontend (React + TypeScript + Vite)

Port: **5173**

- `HomePage.tsx` — "Connect Discord" button (opens popup), "Join Discord Server" button, shows connected user info
- `CallbackPage.tsx` — OAuth2 redirect URI handler, sends code to BE, notifies parent window via `postMessage`, auto-closes
- `api/discord.ts` — fetch wrapper for all BE calls

## Configuration

```json
{
  "Discord": {
    "ClientId": "1487982134328299682",
    "ClientSecret": "A4j5ZLCw5TQQTX0vgQjl6PpjAv-DIc79",
    "BotToken": "", // <-- MISSING, blocker for join
    "RedirectUri": "http://localhost:5173/callback",
    "GuildId": "1495621544641040444"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5433;Database=social_connect;Username=admin;Password=Herond101"
  }
}
```

## What works

- OAuth2 connect flow: user clicks Connect → popup → Discord authorize → code sent to BE → token exchanged → user info stored in PostgreSQL → popup closes → parent page updated

## What's blocked

**Join guild returns 401 Unauthorized** because `BotToken` is empty.

To fix:

1. Go to https://discord.com/developers/applications → your app → **Bot** section
2. Copy (or reset) the Bot token
3. Invite the bot to the guild:
   ```
   https://discord.com/oauth2/authorize?client_id=1487982134328299682&scope=bot&permissions=1
   ```
4. Paste token into `appsettings.json` → `"BotToken"`

## Discord API — Join Guild

`PUT https://discord.com/api/v10/guilds/{guildId}/members/{userId}` requires **two tokens**:

- `Authorization: Bot <BotToken>` header — proves your app controls the server
- `{ "access_token": "<user_oauth_token>" }` body — proves user consented (via `guilds.join` scope)

The bot must already be a member of the target guild.

## Run Instructions

```bash
# Backend
cd backend
dotnet ef database update   # apply migrations (create migration first if needed)
dotnet run                  # http://localhost:5287

# Frontend
cd frontend
npm install
npm run dev                 # http://localhost:5173
```

## Database

Table `discord_users`:

| Column       | Type     | Notes               |
| ------------ | -------- | ------------------- |
| Id           | UUID     | PK                  |
| DiscordId    | string   | Unique index        |
| Username     | string   |                     |
| Avatar       | string?  | Nullable            |
| AccessToken  | string   | OAuth2 access token |
| RefreshToken | string?  | Nullable            |
| ConnectedAt  | DateTime | Default: UTC now    |
