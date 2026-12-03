import { createApi } from "@reduxjs/toolkit/query/react";
import { baseQuery } from "./baseQuery";

export const productosApi = createApi({
  reducerPath: "productosApi",
  baseQuery,
  endpoints: (builder) => ({
    getProductos: builder.query({
      query: ({
        precioMin = 0,
        precioMax = 40000,
        pageNumber = 1,
        pageSize = 10,
        orderBy = "nombre asc",
        busqueda = null,
        categorias = null,
        marcas = null,
      }) => {
        const params = new URLSearchParams();

        params.append("precioMin", precioMin);
        params.append("precioMax", precioMax);
        params.append("pageNumber", pageNumber);
        params.append("pageSize", pageSize);
        params.append("orderBy", orderBy);

        if (busqueda) params.append("busqueda", busqueda);
        if (categorias?.length) {
          categorias.forEach((c) => params.append("categorias", c));
        }

        if (marcas?.length) {
          marcas.forEach((m) => params.append("marcas", m));
        }

        return `/productos/cliente?${params.toString()}`;
      },
    }),
    getProductoById: builder.query({
      query: (id) => `/productos/${id}/cliente`,
    }),
    getInventarioProducto: builder.query({
      query: (id) => `/inventarios/producto/${id}`,
    }),
    getInventariosParaCarrito: builder.mutation({
      query: ({ id, productoIds }) => ({
        url: `/inventarios/stock-por-sucursal/${id}`,
        method: "POST",
        body: productoIds,
        headers: {
          "Content-Type": "application/json",
        },
      }),
    }),
    getBuscarProductosCotizacion: builder.query({
      query: ({ busqueda = null, sucursalId }) => {
        const params = new URLSearchParams();

        if (busqueda) params.append("busqueda", busqueda);
        if (busqueda) params.append("sucursalId", sucursalId);
        return `/productos/cotizacion-buscar?${params.toString()}`;
      },
    }),
  }),
});

export const {
  useGetProductosQuery,
  useGetProductoByIdQuery,
  useGetInventarioProductoQuery,
  useGetInventariosParaCarritoMutation,
  useGetBuscarProductosCotizacionQuery,
} = productosApi;
