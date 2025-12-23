// API client for game-related endpoints.
import { http } from "./http";
import type { CreateGameRequest, GameResultResponse, PagedGamesResponse } from "./types";

export const GamesApi = {
  createGame: (req?: CreateGameRequest, signal?: AbortSignal) =>
    http<GameResultResponse>("/games", { method: "POST", body: JSON.stringify(req ?? {}), signal }),

  getById: (id: string, signal?: AbortSignal) =>
    http<GameResultResponse>(`/games/${id}`, { method: "GET", signal }),

  // Paged listing; caller controls page/pageSize.
  listGames: (page: number, pageSize: number, signal?: AbortSignal) =>
    http<PagedGamesResponse>(`/games?page=${page}&pageSize=${pageSize}`, { method: "GET", signal }),

};
