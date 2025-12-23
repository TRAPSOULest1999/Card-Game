// Minimal logging wrapper to avoid noisy console output in production.
import { env } from "../config/env";

const enabled = env.isDev || import.meta.env.VITE_DEBUG_LOGS === "true";

export const log = {
  debug: (...args: unknown[]) => enabled && console.debug(...args),
  info: (...args: unknown[]) => enabled && console.info(...args),
  warn: (...args: unknown[]) => enabled && console.warn(...args),
  error: (...args: unknown[]) => enabled && console.error(...args),
};
