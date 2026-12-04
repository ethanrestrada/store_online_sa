import { fetchBaseQuery } from "@reduxjs/toolkit/query/react";
import { getToken } from "@store/auth";
export { createCotizacionesApi } from "./cotizaciones.js";
export { documentListQuery } from "./documentListQuery.js";

export const DEFAULT_API_URL = "https://localhost:7290/api";

export function createBaseQuery(baseUrl = DEFAULT_API_URL) {
  return fetchBaseQuery({
    baseUrl,
    prepareHeaders: (headers) => {
      const token = getToken();
      if (token) headers.set("Authorization", `Bearer ${token}`);
      return headers;
    },
  });
}
