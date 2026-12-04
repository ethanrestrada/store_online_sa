import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const productosApi = createApi({
  reducerPath: "productosApi",
  baseQuery,
  endpoints: (builder) => ({
    getProductos: builder.query({
      query: ({
        pageNumber = 1,
        pageSize = 10,
        orderBy = "nombre asc",
        busqueda = null,
        categoria = null,
        marca = null,
        filtro = "activo",
      }) => {
        const params = new URLSearchParams();

        params.append("pageNumber", pageNumber);
        params.append("pageSize", pageSize);
        params.append("orderBy", orderBy);
        params.append("filtro", filtro);

        if (busqueda) params.append("busqueda", busqueda);
        if (categoria) params.append("categoria", categoria);
        if (marca) params.append("marca", marca);

        return `/productos/admin?${params.toString()}`;
      },
    }),
    getProductoById: builder.query({
      query: (id) => `/productos/${id}`,
    }),
    getBuscarProductos: builder.query({
      query: (busqueda = null) => {
        const params = new URLSearchParams();

        if (busqueda) params.append("busqueda", busqueda);
        return `/productos/buscar?${params.toString()}`;
      },
    }),
    getBuscarProductosVenta: builder.query({
      query: ({ busqueda = null, sucursalId = 0 }) => {
        const params = new URLSearchParams();

        params.append("sucursalId", sucursalId);

        if (busqueda) params.append("busqueda", busqueda);
        return `/productos/venta-buscar?${params.toString()}`;
      },
    }),
    getBuscarProductosTraslado: builder.query({
      query: ({ busqueda = null, sucursalId }) => {
        const params = new URLSearchParams();

        if (busqueda) params.append("busqueda", busqueda);
        if (busqueda) params.append("sucursalId", sucursalId);
        return `/productos/traslado-buscar?${params.toString()}`;
      },
    }),
    createProducto: builder.mutation({
      query: (nuevoProducto) => ({
        url: "/productos",
        method: "POST",
        body: nuevoProducto,
      }),
    }),
    updateProducto: builder.mutation({
      query: ({ id, ...productoActualizado }) => ({
        url: `/productos/${id}`,
        method: "PUT",
        body: productoActualizado,
      }),
    }),
    getTopVendidos: builder.query({
      query: (sucursalId = null) => {
        const params = new URLSearchParams();
        if (sucursalId) params.append("sucursalId", sucursalId);
        return `/productos/top-vendidos?${params.toString()}`;
      },
    }),

    getBajoStock: builder.query({
      query: (sucursalId = null) => {
        const params = new URLSearchParams();
        if (sucursalId) params.append("sucursalId", sucursalId);
        return `/productos/bajo-stock?${params.toString()}`;
      },
    }),
    getClientesFrecuentes: builder.query({ query: args => `/reportes/clientes-frecuentes?${new URLSearchParams(Object.entries(args).filter(([, value]) => value !== null && value !== undefined && value !== ""))}` }),
    getComprasReporte: builder.query({ query: args => `/reportes/compras?${new URLSearchParams(Object.entries(args).filter(([, value]) => value !== null && value !== undefined && value !== ""))}` }),
    getReporteMensual: builder.query({
      query: ({ mes = null, anio, sucursalId = null } = {}) => {
        const params = new URLSearchParams();
        if (mes) params.append("mes", mes);
        if (anio) params.append("anio", anio);
        if (sucursalId) params.append("sucursalId", sucursalId);
        return `/productos/reporte-mensual?${params.toString()}`;
      },
    }),
  }),
});

export const {
  useGetProductosQuery,
  useGetProductoByIdQuery,
  useGetBuscarProductosQuery,
  useGetBuscarProductosVentaQuery,
  useGetBuscarProductosTrasladoQuery,
  useCreateProductoMutation,
  useUpdateProductoMutation,
  useGetTopVendidosQuery,
  useGetBajoStockQuery,
  useGetReporteMensualQuery,
  useGetClientesFrecuentesQuery,
  useGetComprasReporteQuery,
} = productosApi;
