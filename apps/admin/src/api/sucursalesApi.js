import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const sucursalesApi = createApi({
  reducerPath: "sucursalesApi",
  baseQuery,
  endpoints: (builder) => ({
    getSucursales: builder.query({
      query: ({
        pageNumber = 1,
        pageSize = 10,
        orderBy = "nombre asc",
        busqueda = null,
        filtro = "activo",
      }) => {
        const params = new URLSearchParams();

        params.append("pageNumber", pageNumber);
        params.append("pageSize", pageSize);
        params.append("orderBy", orderBy);
        params.append("filtro", filtro);

        if (busqueda) params.append("busqueda", busqueda);

        return `/sucursales?${params.toString()}`;
      },
    }),
    getSucursalBusqueda: builder.query({
      query: ({ busqueda = null }) => {
        const params = new URLSearchParams();

        if (busqueda) params.append("busqueda", busqueda);

        return `/sucursales/buscar?${params.toString()}`;
      },
    }),
    getSucursalById: builder.query({
      query: (id) => `/sucursales/${id}`,
    }),
  }),
});

export const {
  useGetSucursalesQuery,
  useGetSucursalBusquedaQuery,
  useGetSucursalByIdQuery,
} = sucursalesApi;
