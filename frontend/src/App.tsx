import { BrowserRouter, Routes, Route } from "react-router-dom";
import HomePage from "./pages/HomePage";
import CallbackPage from "./pages/CallbackPage";
import TelegramCallbackPage from "./pages/TelegramCallbackPage";

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<HomePage />} />
        <Route path="/callback" element={<CallbackPage />} />
        <Route path="/telegram-callback" element={<TelegramCallbackPage />} />
      </Routes>
    </BrowserRouter>
  );
}
