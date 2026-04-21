const API_BASE = "http://localhost:5012";

const headers = {
  "Content-Type": "application/json",
  Authorization:
    "Bearer eyJhbGciOiJSUzI1NiIsImtpZCI6IkY4MzJGQzZENjQ4RDRFNUU4MUIzOUNGOTFBMTYyQTE4OUE1NkNERThSUzI1NiIsIng1dCI6Ii1ETDhiV1NOVGw2QnM1ejVHaFlxR0pwV3plZyIsInR5cCI6ImF0K2p3dCJ9.eyJpc3MiOiJodHRwczovL2hlcm9uZC5vcmciLCJuYmYiOjE3NzY3MzYyMDIsImlhdCI6MTc3NjczNjIwMiwiZXhwIjoxNzc2NzM5ODAyLCJhdWQiOiJodHRwczovL2hlcm9uZC5vcmcvcmVzb3VyY2VzIiwic2NvcGUiOiJwb2ludHMiLCJhbXIiOlsicHdkIl0sImNsaWVudF9pZCI6Imhlcm9uZC1icm93c2VyIiwic3ViIjoiMTc3NjE1MzIyODYzNiIsImF1dGhfdGltZSI6MTc3NjQxMTM0MiwiaWRwIjoibG9jYWwiLCJlbWFpbCI6InBvaW50MDFAeW9wbWFpbC5jb20iLCJ1c2VybmFtZSI6InBvaW50MDFAeW9wbWFpbC5jb20iLCJ2ZXJpZmllZF9lbWFpbCI6dHJ1ZSwiZW1haWxfdmFsaWQiOnRydWUsInBpY3R1cmUiOiJodHRwczovL3N0b3JhZ2UuZ29vZ2xlYXBpcy5jb20vaGVyb25kLWRldi1hY2NvdW50cy9wcm9maWxlLXBob3Rvcy9kZWZhdWx0L2F2YXRhcl85LnBuZyIsImhlcm9uZF9pZCI6InBvaW50MDEuaGVyb25kIiwiYWNjb3VudF9pZCI6IjAxOWQ4YWZhLWFkMTktN2EwMy05MTFmLTVjY2IxNzE3YjY0ZCIsInZlcnNpb24iOiIyIiwic2lkIjoiNzQ5NjNDQUE4QTcxODM1NDIwOEY3MDg3Q0U5NjlDOTkiLCJqdGkiOiJCRDhDOEMwQTMyNUFENDQ0NjdFOThBQTVGQ0ZFOTNERCJ9.GCzw4MwxToRV66WtO0CE7frF62RMKgd5Yix5MXplFq5LPCTzHqmQhfiNglQ3JLg4lGapP_XrZNgrcpoaLbenGeEADTxrONN_loZ2yhzqRLbGNvFu97CYoubgEkyx1VSACu5Y2Zk0EIGzkY66Tv69pGhzMLBCt7Saxwalv_LpO31Uzvq_JHgjQ6pvN49r5Mb2GHacUIMG7-q4k6zNmgtfpLJfp3JJjBbDhBj-SCkrcNWeRThTAvMtyjJFh9CO7_vwbyJFlkLBebXJGtkugDiLtTHvafI-kfAWhmqH04_vosiGJvPw0Svcw4xMe1iZF5VqzSwrUav7urNaCVxB57UfOw",
};

export async function getAuthUrl(): Promise<string> {
  const res = await fetch(`${API_BASE}/api/user-socials/discord/auth-url`, {
    headers,
  });
  const data = await res.json();
  return data.authUrl;
}

export async function sendCallback(
  code: string,
): Promise<{ discordId: string; username: string; avatar: string | null }> {
  const res = await fetch(`${API_BASE}/api/user-socials/discord/callback`, {
    method: "POST",
    headers,
    body: JSON.stringify({ code }),
  });
  if (!res.ok) throw new Error("Callback failed");
  return res.json();
}

export async function joinChannel(
  accessToken: string,
): Promise<{ message: string }> {
  const res = await fetch(`${API_BASE}/api/user-socials/discord/join-channel`, {
    method: "POST",
    headers,
    body: JSON.stringify({ accessToken }),
  });
  if (!res.ok) throw new Error("Join channel failed");
  return res.json();
}
