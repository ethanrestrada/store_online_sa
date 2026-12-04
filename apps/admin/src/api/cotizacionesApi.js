import { createCotizacionesApi } from "@store/api";
import { baseQuery } from "./baseQuery";
export const cotizacionesApi = createCotizacionesApi(baseQuery);
export const { useGetQuoteProductsQuery, useGetCotizacionesQuery, useGetCotizacionQuery, useUpdateCotizacionMutation, useSetQuoteStateMutation } = cotizacionesApi;
