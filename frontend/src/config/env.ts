// Centralized, typed access to frontend environment variables.
const apiBaseUrl =
  import.meta.env.VITE_API_BASE_URL ??
  import.meta.env.VITE_API_BASE ??
  "http://localhost:5294/api/v1";

export const env = {
  apiBaseUrl,
  isDev: import.meta.env.DEV,
};
