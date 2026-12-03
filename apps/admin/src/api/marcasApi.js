import { createApi } from "@reduxjs/toolkit/query/react";
import { baseQuery } from "./baseQuery";

export const marcasApi = createApi({
  reducerPath: "marcas",
  baseQuery,
  endpoints: (builder) => ({
    getMarcas: builder.query({
      query: () => "/marcas",
    }),
    getMarcasProducto: builder.query({
      query: ({
        precioMin = 0,
        precioMax = 1000000,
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
    getMarcasPaginadas: builder.query({
      query: ({
        pageNumber = 1,
        pageSize = 10,
        orderBy = "nombre asc",
        filtro = "activo",
        busqueda = null,
      }) => {
        const params = new URLSearchParams();
        params.append("pageNumber", pageNumber);
        params.append("pageSize", pageSize);
        params.append("orderBy", orderBy);
        params.append("filtro", filtro);
        if (busqueda) params.append("busqueda", busqueda);

        return `/marcas/paginados?${params.toString()}`;
      },
    }),
    getMarcaById: builder.query({
      query: (id) => `/marcas/${id}`,
    }),
    createMarca: builder.mutation({
      query: (body) => ({
        url: "/marcas",
        method: "POST",
        body,
      }),
    }),
    updateMarca: builder.mutation({
      query: ({ id, ...body }) => ({
        url: `/marcas/${id}`,
        method: "PUT",
        body: body,
      }),
    }),
  }),
});

export const {
  useGetMarcasQuery,
  useGetMarcasProductoQuery,
  useGetMarcasPaginadasQuery,
  useGetMarcaByIdQuery,
  useCreateMarcaMutation,
  useUpdateMarcaMutation,
} = marcasApi;
