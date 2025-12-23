// Shared API response/command shapes.
export type CardResponse = {
  rank: string;
  suit: string;
  value: number;
  deckId: number;
};

export type PlayerResultResponse = {
  playerId: string;
  seat: number;
  name: string;
  cards: CardResponse[];
  handSum: number;
  suitProduct: number | null;
  tieBreakerApplied: boolean;
  isWinner: boolean;
};

export type GameResultResponse = {
  gameId: string;
  createdAt: string;
  players: PlayerResultResponse[];
  winnerPlayerIds: string[];
  tieBreakOccurred: boolean;
};

export type CreateGameRequest = {
  playerNames?: string[];
};

export type GameListItem = {
  gameId: string;
  createdAt: string;
};

export type PagedGamesResponse = {
  items: GameListItem[];
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
};

export type ApiErrorEnvelope = {
  error: {
    code: string;
    message: string;
    traceId?: string;
    details?: Record<string, string[]>;
  };
};
