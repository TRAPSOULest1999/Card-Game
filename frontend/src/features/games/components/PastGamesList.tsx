// Paginated list of previously created games.
import { Link } from "react-router-dom";
import { useState } from "react";
import { useGamesList } from "../hooks/useGamesList";
import { ErrorBanner } from "../../../shared/components/ErrorBanner";

export function PastGamesList() {
  const [page, setPage] = useState(1);
  const pageSize = 10;

  const { data, loading, error, reload } = useGamesList(page, pageSize);

  return (
    <section className="panel">
      <div className="panel-head">
        <h2>Past games</h2>
        <button className="cg-btn secondary" onClick={reload} disabled={loading}>
          Refresh
        </button>
      </div>

      {error ? <ErrorBanner error={error} onRetry={reload} /> : null}

      {!data && loading ? <div className="muted">Loading...</div> : null}

      {data?.items?.length ? (
        <>
          <ul className="list">
            {data.items.map((g) => (
              <li key={g.gameId} className="list-item">
                {/* Preserve paging context for the back link on the details page. */}
                <Link className="cg-link" to={`/games/${g.gameId}?from=history&page=${page}`}>
                  {g.gameId}
                </Link>
                <span className="muted">{new Date(g.createdAt).toLocaleString()}</span>
              </li>
            ))}
          </ul>

          <div className="pager">
            <button
              className="cg-btn secondary"
              onClick={() => setPage((p) => Math.max(1, p - 1))}
              disabled={page <= 1}
            >
              Prev
            </button>

            <span className="muted">
              Page {data.page} / {data.totalPages}
            </span>

            <button
              className="cg-btn secondary"
              onClick={() => setPage((p) => Math.min(data.totalPages, p + 1))}
              disabled={page >= data.totalPages}
            >
              Next
            </button>
          </div>
        </>
      ) : (
        !loading ? <div className="muted">No games yet.</div> : null
      )}
    </section>
  );
}
