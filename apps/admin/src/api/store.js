import { mantenimientoApi } from "./mantenimientoApi";
import { cotizacionesApi } from "./cotizacionesApi";
import { pedidosApi } from "./pedidosApi";
import { configureStore } from "@reduxjs/toolkit";
import { productosApi } from "../api/productosApi";
import { loginApi } from "./loginApi";
import { marcasApi } from "./marcasApi";
import { categoriasApi } from "./categoriasApi";
import { sucursalesApi } from "./sucursalesApi";
import { clientesApi } from "./clientesApi";
import { promocionesApi } from "./promocionesApi";
import { usuariosApi } from "./usuariosApi";
import { inventariosApi } from "./inventariosApi";
import { ventasApi } from "./ventasApi";
import { logsApi } from "./logsApi";
import { trasladosApi } from "./trasladosApi";
import { backupApi } from "./backupApi";

export const store = configureStore({
  reducer: {
    [mantenimientoApi.reducerPath]: mantenimientoApi.reducer,
    [cotizacionesApi.reducerPath]: cotizacionesApi.reducer,
    [pedidosApi.reducerPath]: pedidosApi.reducer,
    [loginApi.reducerPath]: loginApi.reducer,
    [productosApi.reducerPath]: productosApi.reducer,
    [marcasApi.reducerPath]: marcasApi.reducer,
    [categoriasApi.reducerPath]: categoriasApi.reducer,
    [sucursalesApi.reducerPath]: sucursalesApi.reducer,
    [clientesApi.reducerPath]: clientesApi.reducer,
    [promocionesApi.reducerPath]: promocionesApi.reducer,
    [usuariosApi.reducerPath]: usuariosApi.reducer,
    [inventariosApi.reducerPath]: inventariosApi.reducer,
    [ventasApi.reducerPath]: ventasApi.reducer,
    [logsApi.reducerPath]: logsApi.reducer,
    [trasladosApi.reducerPath]: trasladosApi.reducer,
    [backupApi.reducerPath]: backupApi.reducer,
  },
  middleware: (getDefaultMiddleware) =>
    getDefaultMiddleware().concat(
      mantenimientoApi.middleware,
      cotizacionesApi.middleware,
      pedidosApi.middleware,
      loginApi.middleware,
      productosApi.middleware,
      marcasApi.middleware,
      categoriasApi.middleware,
      sucursalesApi.middleware,
      clientesApi.middleware,
      promocionesApi.middleware,
      usuariosApi.middleware,
      inventariosApi.middleware,
      ventasApi.middleware,
      logsApi.middleware,
      trasladosApi.middleware,
      backupApi.middleware
    ),
});

export function resetApiCaches() {
  for (const api of [mantenimientoApi, cotizacionesApi, pedidosApi, loginApi, productosApi, marcasApi, categoriasApi,
    sucursalesApi, clientesApi, promocionesApi, usuariosApi, inventariosApi,
    ventasApi, logsApi, trasladosApi, backupApi]) {
    store.dispatch(api.util.resetApiState());
  }
}
