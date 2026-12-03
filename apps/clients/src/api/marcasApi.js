import { createApi } from "@reduxjs/toolkit/query/react";
import { baseQuery } from "./baseQuery";

export const marcasParaProductoApi = createApi({
  reducerPath: "marcasParaProducto",
  baseQuery,
  endpoints: (builder) => ({
    getMarcasProducto: builder.query({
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

        return `/productos/marcas?${params.toString()}`;
      },
    }),
    getMarcas: builder.query({
      query: () => "/marcas/con-imagen",
    }),
  }),
});

export const { useGetMarcasProductoQuery, useGetMarcasQuery } =
  marcasParaProductoApi;
