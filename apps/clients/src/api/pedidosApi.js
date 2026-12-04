import { createApi } from "@reduxjs/toolkit/query/react";
import { baseQuery } from "./baseQuery";

export const pedidosApi = createApi({
  reducerPath: "pedidosApi", baseQuery, tagTypes: ["Pedido"],
  endpoints: builder => ({
    createPedido: builder.mutation({
      query: body => ({ url: "/pedidos", method: "POST", body }), invalidatesTags: ["Pedido"],
    }),
    createPedidoDesdeCarrito: builder.mutation({
      query: ({ solicitudID, sucursalID, detalles }) => ({ url: "/pedidos/desde-carrito", method: "POST", body: { solicitudID, sucursalID, detallesEsperados: detalles } }), invalidatesTags: ["Pedido"],
    }),
    getPedidos: builder.query({
      query: ({ pageNumber = 1 }) => `/pedidos?pageNumber=${pageNumber}&pageSize=10`, providesTags: ["Pedido"],
    }),
    anularPedido: builder.mutation({
      query: id => ({ url: `/pedidos/${id}/anular`, method: "POST" }), invalidatesTags: ["Pedido"],
    }),
  }),
});
export const { useCreatePedidoMutation, useCreatePedidoDesdeCarritoMutation, useGetPedidosQuery, useAnularPedidoMutation } = pedidosApi;
