import { useEffect, useState } from "react";
import { sendCallback } from "../api/discord";

export default function CallbackPage() {
  const [status, setStatus] = useState("Connecting...");

  useEffect(() => {
    const params = new URLSearchParams(window.location.search);
    const code = params.get("code");

    if (!code) {
      setStatus("No authorization code found.");
      return;
    }

    sendCallback(code)
      .then((user) => {
        setStatus(`Connected as ${user.username}!`);
        localStorage.setItem("discord_user", JSON.stringify(user));
        if (window.opener) {
          window.opener.postMessage(
            { type: "discord_connected", user },
            window.location.origin
          );
        }
        setTimeout(() => window.close(), 1500);
      })
      .catch(() => setStatus("Failed to connect. Please try again."));
  }, []);

  return (
    <div style={{ textAlign: "center", marginTop: 80 }}>
      <p>{status}</p>
    </div>
  );
}
