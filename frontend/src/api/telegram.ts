const API_BASE = "http://localhost:5287";

export interface TelegramUser {
  telegramId: string;
  firstName: string;
  username: string | null;
  photoUrl: string | null;
}

export async function getClientId(): Promise<string> {
  const res = await fetch(`${API_BASE}/api/telegram/client-id`);
  const data = await res.json();
  return data.clientId;
}

export async function sendLoginData(data: any): Promise<TelegramUser> {
  const res = await fetch(`${API_BASE}/api/telegram/callback`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(data),
  });
  if (!res.ok) throw new Error("Telegram callback failed");
  return res.json();
}

export async function joinChannel(
  telegramId: string,
): Promise<{ message: string; inviteLink: string | null }> {
  const res = await fetch(`${API_BASE}/api/telegram/join-channel`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ telegramId }),
  });
  if (!res.ok) throw new Error("Join channel failed");
  return res.json();
}
