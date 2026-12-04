import { clearSession } from "@store/auth";
import { clientesApi } from "../api/clientesApi";
import { pedidosApi } from "../api/pedidosApi";
import { carritosApi } from "../api/carritosApi";
import { cotizacionesApi } from "../api/cotizacionesApi";

export function resetCustomerCaches(dispatch) {
  for (const api of [clientesApi, pedidosApi, carritosApi, cotizacionesApi]) dispatch(api.util.resetApiState());
}
export function notifyCustomerSession() { window.dispatchEvent(new Event("customer-session-changed")); }
export function saveCustomerSession(response, dispatch) {
  resetCustomerCaches(dispatch);
  localStorage.setItem("token", response.token);
  localStorage.setItem("user", JSON.stringify(response.usuario));
  notifyCustomerSession();
}
export function endCustomerSession(dispatch) {
  clearSession();
  resetCustomerCaches(dispatch);
  notifyCustomerSession();
}
