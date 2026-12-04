import { createCotizacionesApi } from "@store/api";
import { baseQuery } from "./baseQuery";
export const cotizacionesApi = createCotizacionesApi(baseQuery);
export const { useGetCotizacionesQuery, useGetCotizacionQuery, useCreateCotizacionMutation, useQuoteFromCartMutation,
  useUpdateCotizacionMutation, useSetQuoteStateMutation } = cotizacionesApi;
