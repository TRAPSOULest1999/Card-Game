import { Link, useNavigate, useParams, useSearchParams } from "react-router-dom";
import { useGameById } from "../hooks/useGameById";
import { useCreateGame } from "../hooks/useCreateGame";
import { ErrorBanner } from "../../../shared/components/ErrorBanner";
import { LoadingOverlay } from "../../../shared/components/LoadingOverlay";
import { PlayerPanel } from "../components/PlayerPanel";

export function GamePage() {
  const { id } = useParams();
  const [searchParams] = useSearchParams();
  const nav = useNavigate();

  const { data, loading, error, reload } = useGameById(id);

  // Re-deal creates a new game (new deal) and navigates to it
  const { create, loading: redealing, error: redealError } = useCreateGame();

  const onRedeal = async () => {
    const res = await create();
    if (res) nav(`/games/${res.gameId}`);
  };

  // Determine where "Back" should go
  const from = searchParams.get("from");
  const page = searchParams.get("page") ?? "1";
  const backHref = from === "history" ? `/games?page=${page}` : "/";

  const busy = loading || redealing;

  return (
    <div className="app">
      <div className="topbar">
        <Link to={backHref} className="cg-link">
          {"\u2190"} Back
        </Link>

        <div className="topbar-actions">
          <button className="cg-btn secondary" onClick={reload} disabled={busy}>
            Refresh
          </button>

          <button className="cg-btn" onClick={onRedeal} disabled={redealing}>
            {redealing ? "Re-dealing..." : "Re-deal"}
          </button>
        </div>
      </div>

      {error ? <ErrorBanner error={error} onRetry={reload} /> : null}
      {redealError ? <ErrorBanner error={redealError} onRetry={onRedeal} /> : null}

      <LoadingOverlay
        show={busy}
        label={redealing ? "Re-dealing..." : "Loading game..."}
      />

      {data ? (
        <>
          <div className="game-meta">
            <div>
              <b>Game:</b> {data.gameId}
            </div>
            <div>
              <b>Created:</b> {new Date(data.createdAt).toLocaleString()}
            </div>
            <div>
              <b>Winners:</b> {data.winnerPlayerIds.join(", ")}
              {data.tieBreakOccurred ? " (tie-break)" : ""}
            </div>
          </div>

          <div className="players">
            {data.players
              .slice()
              .sort((a, b) => a.seat - b.seat)
              .map((p) => (
                <PlayerPanel key={p.playerId} p={p} />
              ))}
          </div>
        </>
      ) : null}
    </div>
  );
}