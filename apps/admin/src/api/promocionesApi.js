import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const promocionesApi = createApi({
  reducerPath: "promocionesApi",
  baseQuery,
  endpoints: (builder) => ({
    getPromociones: builder.query({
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

        return `/promociones?${params.toString()}`;
      },
    }),
    getPromocionById: builder.query({
      query: (id) => `/promociones/${id}`,
    }),
    getProductosPromocion: builder.query({
      query: (promocionId) => `productopromocion/promocion/${promocionId}`,
    }),
    createPromocion: builder.mutation({
      query: (nuevaPromocion) => ({
        url: "/promociones",
        method: "POST",
        body: nuevaPromocion,
      }),
    }),
    updatePromocion: builder.mutation({
      query: ({ id, ...promocionActualizada }) => ({
        url: `/promociones/${id}`,
        method: "PUT",
        body: promocionActualizada,
      }),
    }),
    createProductoPromocion: builder.mutation({
      query: (body) => ({
        url: "/productopromocion",
        method: "POST",
        body,
      }),
    }),
    activarProductoPromocion: builder.mutation({
      query: (ids) => ({
        url: `/productopromocion/activar`,
        method: "PATCH",
        body: ids,
      }),
    }),
    desactivarProductoPromocion: builder.mutation({
      query: (ids) => ({
        url: `/productopromocion/desactivar`,
        method: "PATCH",
        body: ids,
      }),
    }),
  }),
});

export const {
  useGetPromocionesQuery,
  useGetPromocionByIdQuery,
  useGetProductosPromocionQuery,
  useCreatePromocionMutation,
  useUpdatePromocionMutation,
  useCreateProductoPromocionMutation,
  useActivarProductoPromocionMutation,
  useDesactivarProductoPromocionMutation,
} = promocionesApi;
