import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const ventasApi = createApi({
  reducerPath: "ventasApi",
  baseQuery,
  endpoints: (builder) => ({
    getVentas: builder.query({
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
        params.append("sucursalID", sucursalID);

        if (busqueda) params.append("busqueda", busqueda);

        return `/ventas?${params.toString()}`;
      },
    }),
    getVentaById: builder.query({
      query: (id) => `/ventas/${id}`,
    }),
    getSerie: builder.query({
      query: () => "/ventas/serie",
    }),
    getProductosVenta: builder.query({
      query: (ventaId) => `/detallesventa/${ventaId}`,
    }),
    createVenta: builder.mutation({
      query: (body) => ({
        url: "/ventas",
        method: "POST",
        body,
      }),
    }),
    updateVenta: builder.mutation({
      query: ({ id, ...ventaActualizada }) => ({
        url: `/ventas/${id}`,
        method: "PUT",
        body: ventaActualizada,
      }),
    }),
    createProductoVenta: builder.mutation({
      query: (body) => ({
        url: "/detallesventa",
        method: "POST",
        body,
      }),
    }),
    desactivarProductoVenta: builder.mutation({
      query: (ids) => ({
        url: `/detallesventa/desactivar`,
        method: "PATCH",
        body: ids,
      }),
    }),
  }),
});

export const {
  useGetVentasQuery,
  useGetVentaByIdQuery,
  useGetSerieQuery,
  useGetProductosVentaQuery,
  useCreateVentaMutation,
  useUpdateVentaMutation,
  useDesactivarProductoVentaMutation,
  useCreateProductoVentaMutation,
} = ventasApi;
