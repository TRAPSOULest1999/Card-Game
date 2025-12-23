// Player summary panel for a game result.
import type { PlayerResultResponse } from "../../../api/types";
import { CardTile } from "./CardTile";

export function PlayerPanel({ p }: { p: PlayerResultResponse }) {
  return (
    <section className={`player ${p.isWinner ? "winner" : ""}`}>
      <header className="player-header">
        <div>
          <div className="player-title">
            {/* Trophy is a fast, dependency-free winner indicator */}
            {p.isWinner ? (
              <span
                title="Winner"
                aria-label="Winner"
                style={{ marginRight: 8 }}
              >
                {"\uD83C\uDFC6"}{/* 🏆 */}
              </span>
            ) : null}

            Seat {p.seat}: {p.name}
          </div>

          <div className="player-meta">
            HandSum: <b>{p.handSum}</b>
            {p.tieBreakerApplied ? (
              <>
                {" - "}SuitProduct: <b>{p.suitProduct}</b>
              </>
            ) : null}
          </div>
        </div>
      </header>

      <div className="hand-grid">
        {p.cards.map((c, idx) => (
          <CardTile key={`${p.playerId}-${idx}`} card={c} />
        ))}
      </div>
    </section>
  );
}
