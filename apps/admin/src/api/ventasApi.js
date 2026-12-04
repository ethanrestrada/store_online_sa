import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const ventasApi = createApi({
  reducerPath: "ventasApi",
  baseQuery,
  tagTypes: ["Venta"],
  endpoints: (builder) => ({
    getVentas: builder.query({
      providesTags: ["Venta"],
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
      providesTags: ["Venta"],
      query: (id) => `/ventas/${id}`,
    }),
    getSerie: builder.query({
      query: () => "/ventas/serie",
    }),
    getProductosVenta: builder.query({
      providesTags: ["Venta"],
      query: (ventaId) => `/detallesventa/${ventaId}`,
    }),
    createVenta: builder.mutation({
      invalidatesTags: (result, error) => error ? [] : ["Venta"],
      query: (body) => ({
        url: "/ventas",
        method: "POST",
        body,
      }),
    }),
    updateVenta: builder.mutation({
      invalidatesTags: (result, error) => error ? [] : ["Venta"],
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
