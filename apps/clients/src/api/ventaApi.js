import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const ventasApi = createApi({
  reducerPath: "ventasApi",
  baseQuery,
  endpoints: (builder) => ({
    createVenta: builder.mutation({
      query: (body) => ({
        url: "/ventas",
        method: "POST",
        body,
      }),
    }),
  }),
});

export const { useCreateVentaMutation } = ventasApi;
