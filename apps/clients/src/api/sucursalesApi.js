import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const sucursalesApi = createApi({
  reducerPath: "sucursalesApi",
  baseQuery,
  endpoints: (builder) => ({
    getSucursalBusqueda: builder.query({
      query: (busqueda = null) => {
        const params = new URLSearchParams();

        if (busqueda) params.append("busqueda", busqueda);

        return `/sucursales/buscar?${params.toString()}`;
      },
    }),
  }),
});

export const { useGetSucursalBusquedaQuery } = sucursalesApi;
