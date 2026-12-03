import { createBaseQuery } from "@store/api";

export const baseQuery = createBaseQuery(
  import.meta.env.VITE_API_BASE_URL || import.meta.env.VITE_API_URL || undefined
);
