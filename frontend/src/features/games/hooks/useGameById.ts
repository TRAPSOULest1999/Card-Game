// Hook to load a game by id with cancellation support.
import { useEffect, useState } from "react";
import { GamesApi } from "../../../api/games";
import type { GameResultResponse } from "../../../api/types";
import { ApiError } from "../../../api/http";

export function useGameById(id: string | undefined) {
  const [data, setData] = useState<GameResultResponse | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<ApiError | null>(null);

  const load = async (signal?: AbortSignal) => {
    if (!id) return;
    setLoading(true);
    setError(null);
    try {
      const res = await GamesApi.getById(id, signal);
      setData(res);
    } catch (e) {
      // Ignore abort errors
      if ((e as any)?.name !== "AbortError") setError(e as ApiError);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (!id) return;
    const ac = new AbortController();
    void load(ac.signal);
    return () => ac.abort();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [id]);

  return { data, loading, error, reload: () => load() };
}
