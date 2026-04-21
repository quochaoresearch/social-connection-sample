import { useCallback, useEffect, useRef, useState } from "react";
import {
  getAuthUrl as getDiscordAuthUrl,
  joinChannel as joinDiscordChannel,
} from "../api/discord";
import {
  getClientId,
  sendLoginData,
  joinChannel as joinTelegramChannel,
  type TelegramUser,
} from "../api/telegram";

interface DiscordUser {
  discordId: string;
  username: string;
  avatar: string | null;
}

export default function HomePage() {
  const [discordUser, setDiscordUser] = useState<DiscordUser | null>(() => {
    const saved = localStorage.getItem("discord_user");
    return saved ? JSON.parse(saved) : null;
  });
  const [telegramUser, setTelegramUser] = useState<TelegramUser | null>(() => {
    const saved = localStorage.getItem("telegram_user");
    return saved ? JSON.parse(saved) : null;
  });
  const [status, setStatus] = useState("");
  const [telegramClientId, setTelegramClientId] = useState<string | null>(null);
  const telegramWidgetRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const handler = (event: MessageEvent) => {
      if (event.data?.type === "discord_connected") {
        const userData = event.data.user as DiscordUser;
        setDiscordUser(userData);
        localStorage.setItem("discord_user", JSON.stringify(userData));
        setStatus("Discord connected!");
      }
    };
    window.addEventListener("message", handler);
    return () => window.removeEventListener("message", handler);
  }, []);

  const handleTelegramCallback = useCallback(async (data: any) => {
    if (data.error) {
      setStatus(data.error);
      return;
    }
    setStatus("Verifying Telegram login...");
    try {
      const tgUser = await sendLoginData({ idToken: data.id_token });
      setTelegramUser(tgUser);
      localStorage.setItem("telegram_user", JSON.stringify(tgUser));
      setStatus("Telegram connected!");
    } catch {
      setStatus("Failed to verify Telegram login.");
    }
  }, []);

  useEffect(() => {
    getClientId()
      .then(setTelegramClientId)
      .catch(() => {});
  }, []);

  useEffect(() => {
    if (!telegramClientId || !telegramWidgetRef.current) return;

    (window as any).onTelegramAuth = (data: any) => {
      handleTelegramCallback(data);
    };

    const container = telegramWidgetRef.current;
    container.innerHTML = "";

    const script = document.createElement("script");
    script.src = "https://oauth.telegram.org/js/telegram-login.js?3";
    script.setAttribute("data-client-id", telegramClientId);
    script.setAttribute("data-onauth", "onTelegramAuth(data)");
    script.setAttribute("data-request-access", "write");
    script.async = true;
    container.appendChild(script);

    const btn = document.createElement("button");
    btn.className = "tg-auth-button";
    btn.setAttribute("data-style", "outlined icon shine");
    btn.textContent = "Sign In with Telegram";
    container.appendChild(btn);

    return () => {
      delete (window as any).onTelegramAuth;
    };
  }, [telegramClientId, handleTelegramCallback]);

  const handleDiscordConnect = async () => {
    setStatus("Opening Discord login...");
    const url = await getDiscordAuthUrl();
    window.open(url, "discord-oauth", "width=500,height=700");
  };

  const handleDiscordJoin = async () => {
    if (!discordUser) {
      await handleDiscordConnect();
      return;
    }
    setStatus("Joining guild...");
    try {
      const result = await joinDiscordChannel(discordUser.discordId);
      setStatus(result.message);
    } catch {
      setStatus("Failed to join guild.");
    }
  };

  const handleTelegramJoin = async () => {
    if (!telegramUser) {
      setStatus("Please connect Telegram first using the button above.");
      return;
    }
    setStatus("Joining Telegram channel...");
    try {
      const result = await joinTelegramChannel(telegramUser.telegramId);
      if (result.inviteLink) {
        window.open(result.inviteLink, "_blank");
      }
      setStatus(result.message);
    } catch {
      setStatus("Failed to join Telegram channel.");
    }
  };

  const handleTelegramDisconnect = () => {
    setTelegramUser(null);
    localStorage.removeItem("telegram_user");
    setStatus("");
  };

  const discordAvatarUrl = discordUser?.avatar
    ? `https://cdn.discordapp.com/avatars/${discordUser.discordId}/${discordUser.avatar}.png`
    : null;

  return (
    <div style={{ maxWidth: 400, margin: "80px auto", textAlign: "center" }}>
      <h1>Social Connect</h1>

      {/* Discord Section */}
      <h3 style={{ marginTop: 24 }}>Discord</h3>
      {discordUser && (
        <div style={{ margin: "12px 0" }}>
          {discordAvatarUrl && (
            <img
              src={discordAvatarUrl}
              alt="avatar"
              style={{ width: 48, height: 48, borderRadius: "50%" }}
            />
          )}
          <p>
            Connected as <strong>{discordUser.username}</strong>
          </p>
        </div>
      )}
      <div style={{ display: "flex", flexDirection: "column", gap: 10 }}>
        <button onClick={handleDiscordConnect} style={discordBtnStyle}>
          {discordUser ? "Reconnect Discord" : "Connect Discord"}
        </button>
        <button onClick={handleDiscordJoin} style={discordBtnStyle}>
          Join Discord Server
        </button>
      </div>

      {/* Telegram Section */}
      <h3 style={{ marginTop: 32 }}>Telegram</h3>
      {telegramUser && (
        <div style={{ margin: "12px 0" }}>
          {telegramUser.photoUrl && (
            <img
              src={telegramUser.photoUrl}
              alt="avatar"
              style={{ width: 48, height: 48, borderRadius: "50%" }}
            />
          )}
          <p>
            Connected as{" "}
            <strong>{telegramUser.username || telegramUser.firstName}</strong>
          </p>
          <button
            onClick={handleTelegramDisconnect}
            style={{
              ...telegramBtnStyle,
              background: "#999",
              marginBottom: 10,
            }}
          >
            Disconnect
          </button>
        </div>
      )}
      <div style={{ display: "flex", flexDirection: "column", gap: 10, alignItems: "center" }}>
        <div ref={telegramWidgetRef} />
        <button onClick={handleTelegramJoin} style={telegramBtnStyle}>
          Join Telegram Channel
        </button>
      </div>

      {status && <p style={{ marginTop: 20 }}>{status}</p>}
    </div>
  );
}

const discordBtnStyle: React.CSSProperties = {
  padding: "12px 24px",
  fontSize: 16,
  cursor: "pointer",
  border: "1px solid #ccc",
  borderRadius: 6,
  background: "#5865F2",
  color: "#fff",
};

const telegramBtnStyle: React.CSSProperties = {
  padding: "12px 24px",
  fontSize: 16,
  cursor: "pointer",
  border: "1px solid #ccc",
  borderRadius: 6,
  background: "#0088cc",
  color: "#fff",
};
