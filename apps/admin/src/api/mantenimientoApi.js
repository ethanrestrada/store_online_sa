import { createApi } from "@reduxjs/toolkit/query/react";
import { baseQuery } from "./baseQuery";
import { maintenanceEntities } from "../utils/maintenanceWorkflow";
export const mantenimientoApi = createApi({
  reducerPath: "mantenimientoApi", baseQuery,
  endpoints: builder => ({
    toggleEntity: builder.mutation({
      query: ({ entity, id, active }) => {
        if (!maintenanceEntities.includes(entity)) throw new Error("Entidad no válida.");
        return { url: `/${entity}/${id}/${active ? "activar" : "desactivar"}`, method: "PATCH" };
      },
    }),
    getCategoriesAdmin: builder.query({ query: ({ pageNumber = 1, pageSize = 10, filtro = "activo", busqueda = "" }) =>
      `/categorias/administracion?pageNumber=${pageNumber}&pageSize=${pageSize}&filtro=${filtro}&busqueda=${encodeURIComponent(busqueda || "")}` }),
    getCategoryAdmin: builder.query({ query: id => `/categorias/administracion/${id}` }),
    saveCategory: builder.mutation({ query: ({ id, nombre }) => ({ url: id ? `/categorias/${id}` : "/categorias", method: id ? "PUT" : "POST", body: JSON.stringify(nombre), headers: { "Content-Type": "application/json" } }) }),
    saveBranch: builder.mutation({ query: ({ id, ...body }) => ({ url: id ? `/sucursales/${id}` : "/sucursales", method: id ? "PUT" : "POST", body }) }),
  }),
});
export const { useToggleEntityMutation, useGetCategoriesAdminQuery, useGetCategoryAdminQuery, useSaveCategoryMutation, useSaveBranchMutation } = mantenimientoApi;
