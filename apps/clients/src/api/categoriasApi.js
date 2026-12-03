import { createApi } from "@reduxjs/toolkit/query/react";
import { baseQuery } from "./baseQuery";

export const categoriasApi = createApi({
  reducerPath: "categoriasApi",
  baseQuery,
  endpoints: (builder) => ({
    getCategorias: builder.query({
      query: () => "categorias",
    }),
  }),
});

export const categoriasParaProductoApi = createApi({
  reducerPath: "categoriasParaProducto",
  baseQuery,
  endpoints: (builder) => ({
    getCategoriasProducto: builder.query({
      query: ({
        precioMin = 0,
        precioMax = 40000,
        busqueda = null,
        categorias = null,
      }) => {
        const params = new URLSearchParams();

        params.append("precioMin", precioMin);
        params.append("precioMax", precioMax);

        if (busqueda) params.append("busqueda", busqueda);
        if (categorias?.length) {
          categorias.forEach((c) => params.append("categorias", c));
        }

        return `/productos/categorias?${params.toString()}`;
      },
    }),
  }),
});

export const { useGetCategoriasQuery } = categoriasApi;
export const { useGetCategoriasProductoQuery } = categoriasParaProductoApi;
