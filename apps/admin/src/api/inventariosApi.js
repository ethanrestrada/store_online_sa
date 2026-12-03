import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const inventariosApi = createApi({
  reducerPath: "inventariosApi",
  baseQuery,
  endpoints: (builder) => ({
    getInventarioProducto: builder.query({
      query: (id) => {
        return `/inventarios/producto/${id}`;
      },
    }),
    getInventarioSucursal: builder.query({
      query: (sucursalId = 0) => `/inventarios/sucursal/${sucursalId}`,
    }),
    getInventarioProductoSucursal: builder.query({
      query: ({ productoID, sucursalID }) =>
        `/inventarios/producto-sucursal/${productoID}/${sucursalID}`,
    }),
    createInventario: builder.mutation({
      query: (body) => ({
        url: "/inventarios",
        method: "POST",
        body,
      }),
    }),
    updateInventario: builder.mutation({
      query: (body) => ({
        url: "/inventarios",
        method: "PUT",
        body,
      }),
    }),
  }),
});

export const {
  useGetInventarioProductoQuery,
  useGetInventarioSucursalQuery,
  useGetInventarioProductoSucursalQuery,
  useCreateInventarioMutation,
  useUpdateInventarioMutation,
} = inventariosApi;
