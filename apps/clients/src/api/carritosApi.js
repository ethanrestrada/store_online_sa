import { createApi } from "@reduxjs/toolkit/query/react";
import { baseQuery } from "./baseQuery";

const invalidate = (result, error) => error ? [] : ["Carrito"];
export const carritosApi = createApi({
  reducerPath: "carritosApi", baseQuery, tagTypes: ["Carrito"],
  endpoints: builder => ({
    getCarrito: builder.query({ query: () => "/carritos/actual", providesTags: ["Carrito"] }),
    setCartProduct: builder.mutation({
      query: ({ productoID, cantidad }) => ({ url: `/carritos/actual/productos/${productoID}`, method: "PUT", body: { cantidad } }),
      invalidatesTags: invalidate,
    }),
    removeCartProduct: builder.mutation({ query: id => ({ url: `/carritos/actual/productos/${id}`, method: "DELETE" }), invalidatesTags: invalidate }),
    emptyCart: builder.mutation({ query: () => ({ url: "/carritos/actual", method: "DELETE" }), invalidatesTags: invalidate }),
    importCart: builder.mutation({ query: detalles => ({ url: "/carritos/actual/importar", method: "POST", body: { detalles } }), invalidatesTags: invalidate }),
  }),
});
export const { useGetCarritoQuery, useSetCartProductMutation, useRemoveCartProductMutation, useEmptyCartMutation, useImportCartMutation } = carritosApi;
