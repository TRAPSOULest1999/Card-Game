// Hook to page through past games; cancels in-flight fetches on change.
import { useEffect, useState } from "react";
import { GamesApi } from "../../../api/games";
import type { PagedGamesResponse } from "../../../api/types";
import { ApiError } from "../../../api/http";

export function useGamesList(page: number, pageSize: number) {
  const [data, setData] = useState<PagedGamesResponse | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<ApiError | null>(null);

  const load = async (signal?: AbortSignal) => {
    setLoading(true);
    setError(null);
    try {
      const res = await GamesApi.listGames(page, pageSize, signal);
      setData(res);
    } catch (e) {
      if ((e as any)?.name !== "AbortError") setError(e as ApiError);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    const ac = new AbortController();
    void load(ac.signal);
    return () => ac.abort();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [page, pageSize]);

  return { data, loading, error, reload: () => load() };
}
