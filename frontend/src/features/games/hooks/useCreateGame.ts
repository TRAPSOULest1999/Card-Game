// Hook to create a new game and expose loading/error state.
import { useState } from "react";
import { GamesApi } from "../../../api/games";
import type { GameResultResponse } from "../../../api/types";
import { ApiError } from "../../../api/http";

export function useCreateGame() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<ApiError | null>(null);

  const create = async (): Promise<GameResultResponse | null> => {
    setLoading(true);
    setError(null);
    try {
      return await GamesApi.createGame({});
    } catch (e) {
      setError(e as ApiError);
      return null;
    } finally {
      setLoading(false);
    }
  };

  return { create, loading, error, clearError: () => setError(null) };
}
