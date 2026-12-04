import { createApi } from "@reduxjs/toolkit/query/react";
import { documentListQuery } from "./documentListQuery.js";

export function createCotizacionesApi(baseQuery) {
  const invalidatesTags = (result, error) => error ? [] : ["Cotizacion"];
  return createApi({
    reducerPath: "cotizacionesApi", baseQuery, tagTypes: ["Cotizacion"],
    endpoints: builder => ({
      getQuoteProducts: builder.query({
        query: ({ sucursalId, busqueda }) => `/tienda/productos?sucursalId=${sucursalId}&busqueda=${encodeURIComponent(busqueda)}`,
      }),
      getCotizaciones: builder.query({
        query: args => documentListQuery("/cotizaciones", args),
        providesTags: ["Cotizacion"],
      }),
      getCotizacion: builder.query({ query: ({ id }) => `/cotizaciones/${id}`, providesTags: ["Cotizacion"] }),
      createCotizacion: builder.mutation({ query: body => ({ url: "/cotizaciones", method: "POST", body }), invalidatesTags }),
      quoteFromCart: builder.mutation({ query: sucursalID => ({ url: "/cotizaciones/desde-carrito", method: "POST", body: { sucursalID } }), invalidatesTags }),
      updateCotizacion: builder.mutation({ query: ({ id, detalles }) => ({ url: `/cotizaciones/${id}`, method: "PUT", body: { detalles } }), invalidatesTags }),
      setQuoteState: builder.mutation({ query: ({ id, estado }) => ({ url: `/cotizaciones/${id}/estado`, method: "PATCH", body: { estado } }), invalidatesTags }),
    }),
  });
}
