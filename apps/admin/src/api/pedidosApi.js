import { createApi } from "@reduxjs/toolkit/query/react";
import { baseQuery } from "./baseQuery";
import { documentListQuery } from "@store/api";

export const pedidosApi = createApi({
  reducerPath: "pedidosApi", baseQuery, tagTypes: ["Pedido"],
  endpoints: builder => ({
    getPedidos: builder.query({
      query: args => documentListQuery("/pedidos", { estado: "PENDIENTE", ...args }),
      providesTags: ["Pedido"],
    }),
    convertirPedido: builder.mutation({
      query: id => ({ url: `/pedidos/${id}/convertir`, method: "POST" }), invalidatesTags: ["Pedido"],
    }),
    anularPedido: builder.mutation({
      query: id => ({ url: `/pedidos/${id}/anular`, method: "POST" }), invalidatesTags: ["Pedido"],
    }),
  }),
});
export const { useGetPedidosQuery, useConvertirPedidoMutation, useAnularPedidoMutation } = pedidosApi;
