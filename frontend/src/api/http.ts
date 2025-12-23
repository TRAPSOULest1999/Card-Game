// Low-level HTTP wrapper for API calls and error envelope normalization.
import type { ApiErrorEnvelope } from "./types";
import { env } from "../config/env";
import { log } from "../shared/log";

export class ApiError extends Error {
  code: string;
  traceId?: string;
  details?: Record<string, string[]>;
  status?: number;

  constructor(args: { message: string; code: string; status?: number; traceId?: string; details?: Record<string, string[]> }) {
    super(args.message);
    this.name = "ApiError";
    this.code = args.code;
    this.status = args.status;
    this.traceId = args.traceId;
    this.details = args.details;
  }
}

async function toApiError(res: Response): Promise<ApiError> {
  let body: unknown = null;
  try { body = await res.json(); } catch {}

  const env = body as ApiErrorEnvelope | null;
  if (env?.error?.code && env?.error?.message) {
    return new ApiError({
      message: env.error.message,
      code: env.error.code,
      status: res.status,
      traceId: env.error.traceId,
      details: env.error.details,
    });
  }

  log.warn("API request failed without envelope", { status: res.status, url: res.url });
  return new ApiError({ message: "Request failed.", code: "HTTP_ERROR", status: res.status });
}

export async function http<T>(path: string, init?: RequestInit & { signal?: AbortSignal }): Promise<T> {
  const res = await fetch(`${env.apiBaseUrl}${path}`, {
    ...init,
    credentials: init?.credentials ?? "omit",
    headers: {
      "Content-Type": "application/json",
      ...(init?.headers ?? {}),
    },
  });

  if (!res.ok) throw await toApiError(res);
  if (res.status === 204 || res.status === 304) return undefined as T;

  return (await res.json()) as T;
}
