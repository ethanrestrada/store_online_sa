import { configureStore } from "@reduxjs/toolkit";
import { productosApi } from "../api/productosApi";
import { categoriasApi, categoriasParaProductoApi } from "../api/categoriasApi";
import { marcasParaProductoApi } from "../api/marcasApi";
import cartReducer from "./cartSlice";
import sucursalReducer from "./sucursalSlice";
import { sucursalesApi } from "../api/sucursalesApi";
import { loginApi } from "../api/loginApi";
import { clientesApi } from "../api/clientesApi";
import { ventasApi } from "../api/ventaApi";

export const store = configureStore({
  reducer: {
    cart: cartReducer,
    sucursal: sucursalReducer,
    [productosApi.reducerPath]: productosApi.reducer,
    [categoriasApi.reducerPath]: categoriasApi.reducer,
    [categoriasParaProductoApi.reducerPath]: categoriasParaProductoApi.reducer,
    [marcasParaProductoApi.reducerPath]: marcasParaProductoApi.reducer,
    [sucursalesApi.reducerPath]: sucursalesApi.reducer,
    [loginApi.reducerPath]: loginApi.reducer,
    [clientesApi.reducerPath]: clientesApi.reducer,
    [ventasApi.reducerPath]: ventasApi.reducer,
  },
  middleware: (getDefaultMiddleware) =>
    getDefaultMiddleware().concat(
      productosApi.middleware,
      categoriasApi.middleware,
      categoriasParaProductoApi.middleware,
      marcasParaProductoApi.middleware,
      sucursalesApi.middleware,
      loginApi.middleware,
      clientesApi.middleware,
      ventasApi.middleware
    ),
});

store.subscribe(() => {
  const state = store.getState();
  localStorage.setItem("cart", JSON.stringify(state.cart));
  localStorage.setItem("sucursal", JSON.stringify(state.sucursal));
});
