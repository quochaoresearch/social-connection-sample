# Plan: Social Connect Fullstack Website

## Overview

Simplest fullstack app to connect a user's Discord account via OAuth2 and join a Discord channel. No extra frameworks or features beyond what's required.

---

## Tech Stack

| Layer    | Technology                        |
| -------- | --------------------------------- |
| Frontend | React + TypeScript (Vite)         |
| Backend  | .NET 10 Minimal API               |
| ORM      | Entity Framework Core             |
| Database | PostgreSQL                        |
| Auth     | Discord OAuth2 (no identity lib)  |

---

## Project Structure

```
social-connection/
├── frontend/                    # React + TypeScript (Vite)
│   ├── src/
│   │   ├── App.tsx              # Main app with router
│   │   ├── pages/
│   │   │   ├── HomePage.tsx     # "Connect Discord" and "Join Channel" buttons
│   │   │   └── CallbackPage.tsx # OAuth2 redirect — popup that calls BE API
│   │   ├── api/
│   │   │   └── discord.ts       # API client (fetch calls to BE)
│   │   └── main.tsx
│   ├── index.html
│   ├── package.json
│   └── tsconfig.json
│
├── backend/
│   ├── Program.cs               # Minimal API endpoints
│   ├── Models/
│   │   └── DiscordUser.cs       # Entity: Id, DiscordId, Username, Avatar, AccessToken, RefreshToken
│   ├── Data/
│   │   └── AppDbContext.cs      # EF Core DbContext
│   ├── Services/
│   │   └── DiscordService.cs    # OAuth2 token exchange + Discord API calls
│   ├── appsettings.json         # Discord ClientId, ClientSecret, RedirectUri, BotToken, GuildId, DB connection
│   └── backend.csproj
│
├── architecture.md
└── plan.md
```

---

## Database Schema

### Table: `discord_users`

| Column        | Type   | Description                    |
| ------------- | ------ | ------------------------------ |
| Id            | UUID   | Primary key                    |
| DiscordId     | string | Discord user ID                |
| Username      | string | Discord username               |
| Avatar        | string | Avatar hash (nullable)         |
| AccessToken   | string | OAuth2 access token            |
| RefreshToken  | string | OAuth2 refresh token (nullable)|
| ConnectedAt   | DateTime | When user connected           |

---

## API Endpoints (Backend)

| Method | Route                        | Description                                      |
| ------ | ---------------------------- | ------------------------------------------------ |
| GET    | `/api/discord/auth-url`      | Returns Discord OAuth2 authorization URL          |
| POST   | `/api/discord/callback`      | Accepts `code`, exchanges for token, saves user   |
| GET    | `/api/discord/user/{discordId}` | Get stored Discord user info                   |
| POST   | `/api/discord/join-channel`  | Adds user to Discord channel using Bot token      |

---

## Implementation Steps

### Step 1: Backend — Project Setup

1. Create .NET 10 Minimal API project
2. Add NuGet packages: `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`
3. Configure `appsettings.json` with Discord OAuth2 credentials, Bot token, Guild/Channel IDs, and DB connection string
4. Add CORS policy to allow frontend origin

### Step 2: Backend — Database & Model

1. Create `DiscordUser` entity
2. Create `AppDbContext` with `DbSet<DiscordUser>`
3. Register DbContext in `Program.cs`
4. Create initial EF migration and apply

### Step 3: Backend — Discord Service

1. Create `DiscordService` with methods:
   - `GetAuthUrl()` — build Discord OAuth2 URL with `identify` and `guilds.join` scopes
   - `ExchangeCodeAsync(code)` — POST to `https://discord.com/api/oauth2/token` to get access token
   - `GetUserInfoAsync(accessToken)` — GET `https://discord.com/api/users/@me`
   - `AddUserToGuildAsync(discordId, accessToken)` — PUT `https://discord.com/api/guilds/{guildId}/members/{userId}` using Bot token

### Step 4: Backend — API Endpoints

1. `GET /api/discord/auth-url` — return the OAuth2 URL from DiscordService
2. `POST /api/discord/callback` — receive `{ code }`, call ExchangeCode → GetUserInfo → save to DB → return user
3. `GET /api/discord/user/{discordId}` — lookup user in DB
4. `POST /api/discord/join-channel` — receive `{ discordId }`, lookup user, call AddUserToGuild

### Step 5: Frontend — Project Setup

1. Scaffold React + TypeScript project with Vite
2. Install `react-router-dom`
3. Set up routes: `/` → HomePage, `/callback` → CallbackPage

### Step 6: Frontend — Home Page

1. "Connect Discord" button — calls `GET /api/discord/auth-url`, then opens the URL in a popup window
2. "Join Channel" button — checks if user is connected (stored in localStorage), if yes calls `POST /api/discord/join-channel`, if no triggers Connect first
3. Show connected user info (username, avatar) when available

### Step 7: Frontend — Callback Page (Popup)

1. This page is the OAuth2 redirect URI
2. On mount: extract `code` from URL query params
3. Call `POST /api/discord/callback` with the code
4. On success: save Discord user info to localStorage, show success message
5. Notify parent window (via `window.opener.postMessage`) that connection is complete
6. Close popup

---

## Discord OAuth2 Flow

```
User clicks "Connect Discord"
  → FE opens popup to Discord OAuth2 URL
    → User authorizes
      → Discord redirects to FE /callback (popup)
        → FE extracts code from URL
          → FE calls POST /api/discord/callback with code
            → BE exchanges code for access_token
            → BE calls Discord API to get user info
            → BE saves user to PostgreSQL
            → BE returns user info to FE
          → FE saves user info to localStorage
          → FE notifies parent window
          → Popup closes
```

---

## Discord Setup Required (Before Development)

1. Create a Discord Application at https://discord.com/developers/applications
2. Add a Bot to the application
3. Set OAuth2 Redirect URI to `http://localhost:5173/callback`
4. Note down: Client ID, Client Secret, Bot Token
5. Note down: Guild (Server) ID and Channel ID for the target channel
6. Bot must have `MANAGE_CHANNELS` permission and be added to the target server
7. OAuth2 scopes needed: `identify`, `guilds.join`

---

## Configuration

### Backend `appsettings.json`

```json
{
  "Discord": {
    "ClientId": "",
    "ClientSecret": "",
    "BotToken": "",
    "RedirectUri": "http://localhost:5173/callback",
    "GuildId": "",
    "ChannelId": ""
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=social_connect;Username=postgres;Password=postgres"
  }
}
```

---

## Run Instructions

```bash
# Database
# Ensure PostgreSQL is running with a database named social_connect

# Backend (terminal 1)
cd backend
dotnet ef database update
dotnet run
# Runs on http://localhost:5000

# Frontend (terminal 2)
cd frontend
npm install
npm run dev
# Runs on http://localhost:5173
```
