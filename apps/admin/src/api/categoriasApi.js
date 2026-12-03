import { createApi } from "@reduxjs/toolkit/query/react";
import { baseQuery } from "./baseQuery";

export const categoriasApi = createApi({
  reducerPath: "categorias",
  baseQuery,
  endpoints: (builder) => ({
    getCategorias: builder.query({
      query: () => "/categorias",
    }),
  }),
});

export const { useGetCategoriasQuery } = categoriasApi;
