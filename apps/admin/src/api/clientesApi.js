import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const clientesApi = createApi({
  reducerPath: "clientesApi",
  baseQuery,
  endpoints: (builder) => ({
    getClientes: builder.query({
      query: ({
        pageNumber = 1,
        pageSize = 10,
        orderBy = "nombre asc",
        busqueda = null,
        filtro = "activo",
      }) => {
        const params = new URLSearchParams();

        params.append("pageNumber", pageNumber);
        params.append("pageSize", pageSize);
        params.append("orderBy", orderBy);
        params.append("filtro", filtro);

        if (busqueda) params.append("busqueda", busqueda);

        return `/clientes?${params.toString()}`;
      },
    }),
    getClienteById: builder.query({
      query: (id) => `/clientes/${id}`,
    }),
    createCliente: builder.mutation({
      query: (nuevoCliente) => ({
        url: "/clientes",
        method: "POST",
        body: nuevoCliente,
      }),
    }),
    updateCliente: builder.mutation({
      query: ({ id, ...clienteActualizado }) => ({
        url: `/clientes/${id}`,
        method: "PUT",
        body: clienteActualizado,
      }),
    }),
    getBuscarClientes: builder.query({
      query: (busqueda = null) => {
        const params = new URLSearchParams();

        if (busqueda) params.append("busqueda", busqueda);
        return `/clientes/buscar?${params.toString()}`;
      },
    }),
  }),
});

export const {
  useGetClientesQuery,
  useGetClienteByIdQuery,
  useGetBuscarClientesQuery,
  useCreateClienteMutation,
  useUpdateClienteMutation,
} = clientesApi;
