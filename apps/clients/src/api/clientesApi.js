import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const clientesApi = createApi({
  reducerPath: "clientesApi",
  baseQuery,
  endpoints: (builder) => ({
    getCliente: builder.query({
      query: (id) => `/clientes/${id}`,
    }),
    createCliente: builder.mutation({
      query: (nuevoCliente) => ({
        url: "/clientes/registrar-con-token",
        method: "POST",
        body: nuevoCliente,
      }),
    }),
  }),
});

export const { useCreateClienteMutation, useGetClienteQuery } = clientesApi;
