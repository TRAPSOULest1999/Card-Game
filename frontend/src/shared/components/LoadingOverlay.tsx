// Full-screen loading overlay for long-running actions.
export function LoadingOverlay({ show, label }: { show: boolean; label?: string }) {
  if (!show) return null;
  return (
    <div className="cg-loading">
      <div className="cg-loading-card">
        <div className="spinner" />
        <div>{label ?? "Loading..."}</div>
      </div>
    </div>
  );
}
