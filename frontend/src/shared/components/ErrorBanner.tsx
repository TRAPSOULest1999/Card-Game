// User-facing error summary that avoids leaking internal details.
import { ApiError } from "../../api/http";

export function ErrorBanner({ error, onRetry }: { error: ApiError; onRetry?: () => void }) {
  const safeMessage =
    error.code === "VALIDATION_ERROR"
      ? "Invalid input."
      : error.code === "NOT_FOUND"
        ? "Not found."
        : "Request failed.";

  return (
    <div className="cg-error">
      <div className="cg-error-top">
        <div><b>{error.code}</b>: {safeMessage}</div>
        {onRetry ? <button className="cg-btn secondary" onClick={onRetry}>Retry</button> : null}
      </div>

      {error.traceId ? <div className="cg-trace">traceId: {error.traceId}</div> : null}
    </div>
  );
}
