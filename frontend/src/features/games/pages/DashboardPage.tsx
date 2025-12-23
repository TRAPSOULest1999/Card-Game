// Entry page for starting a new game or navigating to history.
import { Link, useNavigate } from "react-router-dom";
import { useCreateGame } from "../hooks/useCreateGame";
import { ErrorBanner } from "../../../shared/components/ErrorBanner";
import { LoadingOverlay } from "../../../shared/components/LoadingOverlay";

export function DashboardPage() {
  const nav = useNavigate();
  const { create, loading, error } = useCreateGame();

  const startNew = async () => {
    const res = await create();
    if (res) nav(`/games/${res.gameId}`);
  };

  return (
    <div className="app">
      <h1>Card Game</h1>

      <div className="actions">
        <button className="cg-btn" onClick={startNew} disabled={loading}>
          {loading ? "Creating..." : "Start new game"}
        </button>

        <Link to="/games" className="cg-btn secondary">
          View past games
        </Link>
      </div>

      <p className="hint">
        Creates a new game, deals 5 cards to 6 players, and returns the winner.
      </p>

      {error ? <ErrorBanner error={error} onRetry={startNew} /> : null}
      <LoadingOverlay show={loading} label="Creating game..." />
    </div>
  );
}
