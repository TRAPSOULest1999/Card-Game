// App routes for the game UI.
import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { DashboardPage } from "./features/games/pages/DashboardPage";
import { GamePage } from "./features/games/pages/GamePage";
import { PastGamesPage } from "./features/games/pages/PastGamesPage";

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<DashboardPage />} />
        <Route path="/games" element={<PastGamesPage />} />
        <Route path="/games/:id" element={<GamePage />} />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  );
}
