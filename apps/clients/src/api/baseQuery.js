import { createBaseQuery } from "@store/api";
import { clearSession, getToken } from "@store/auth";

const query = createBaseQuery(
  import.meta.env.VITE_API_BASE_URL || import.meta.env.VITE_API_URL || undefined
);

export const baseQuery = async (args, api, options) => {
  const token = getToken();
  const result = await query(args, api, options);
  if (token !== getToken()) return { error: { status: "CUSTOM_ERROR", error: "La sesión cambió durante la solicitud." } };
  if (result.error?.status === 401 && token) {
    clearSession();
    window.dispatchEvent(new Event("customer-session-changed"));
  }
  return result;
};
