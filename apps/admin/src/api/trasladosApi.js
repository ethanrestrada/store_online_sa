import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const trasladosApi = createApi({
  reducerPath: "trasladosApi",
  baseQuery,
  tagTypes: ["Traslado"],
  endpoints: (builder) => ({
    getTraslados: builder.query({
      providesTags: ["Traslado"],
      query: ({
        pageNumber = 1,
        pageSize = 10,
        orderBy = "nombre asc",
        filtro = "activo",
        busqueda = null,
        sucursalID = 0,
      }) => {
        const params = new URLSearchParams();

        params.append("pageNumber", pageNumber);
        params.append("pageSize", pageSize);
        params.append("orderBy", orderBy);
        params.append("filtro", filtro);
        params.append("sucursalIDSolicitante", sucursalID);

        if (busqueda) params.append("busqueda", busqueda);

        return `/traslados?${params.toString()}`;
      },
    }),
    getSerieTraslado: builder.query({
      query: () => "/traslados/serie",
    }),
    getTrasladoById: builder.query({
      providesTags: ["Traslado"],
      query: (id) => `/traslados/${id}`,
    }),
    createTraslado: builder.mutation({
      invalidatesTags: ["Traslado"],
      query: (body) => ({
        url: "/traslados",
        method: "POST",
        body,
      }),
    }),
    updateTraslado: builder.mutation({
      invalidatesTags: ["Traslado"],
      query: ({ id, ...body }) => ({
        url: `/traslados/${id}`,
        method: "PUT",
        body,
      }),
    }),
    getProductosTraslado: builder.query({
      query: (trasladoId) => `/detallestraslado/${trasladoId}`,
    }),
  }),
});

export const {
  useGetTrasladosQuery,
  useGetSerieTrasladoQuery,
  useGetTrasladoByIdQuery,
  useCreateTrasladoMutation,
  useGetProductosTrasladoQuery,
  useUpdateTrasladoMutation,
} = trasladosApi;
