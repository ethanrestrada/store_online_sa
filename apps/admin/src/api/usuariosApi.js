import { baseQuery } from "./baseQuery";
import { createApi } from "@reduxjs/toolkit/query/react";

export const usuariosApi = createApi({
  reducerPath: "usuariossApi",
  baseQuery,
  endpoints: (builder) => ({
    getPerfil: builder.query({
      query: () => "/usuarios/actual",
    }),
    getUsuarios: builder.query({
      query: ({
        pageNumber = 1,
        pageSize = 10,
        orderBy = "nombre asc",
        busqueda = null,
        filtro = "activo",
        sucursalID = 0,
      }) => {
        const params = new URLSearchParams();

        params.append("pageNumber", pageNumber);
        params.append("pageSize", pageSize);
        params.append("orderBy", orderBy);
        params.append("filtro", filtro);
        params.append("sucursalID", sucursalID);

        if (busqueda) params.append("busqueda", busqueda);

        return `/usuarios?${params.toString()}`;
      },
    }),
    getUsuarioById: builder.query({
      query: (id) => `/usuarios/${id}`,
    }),
    createUsuario: builder.mutation({
      query: (nuevoUsuario) => ({
        url: "/usuarios",
        method: "POST",
        body: nuevoUsuario,
      }),
    }),
    updateUsuario: builder.mutation({
      query: ({ id, ...usuarioActualizado }) => ({
        url: `/usuarios/${id}`,
        method: "PUT",
        body: usuarioActualizado,
      }),
    }),
  }),
});

export const {
  useGetPerfilQuery,
  useGetUsuariosQuery,
  useGetUsuarioByIdQuery,
  useCreateUsuarioMutation,
  useUpdateUsuarioMutation,
} = usuariosApi;
