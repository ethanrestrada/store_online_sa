import { createBaseQuery } from "@store/api";
import { clearSession, getToken } from "@store/auth";

const query = createBaseQuery(
  import.meta.env.VITE_API_BASE_URL || import.meta.env.VITE_API_URL || undefined
);

export const baseQuery = async (args, api, options) => {
  const token = getToken();
  const result = await query(args, api, options);
  if (result.error?.status === 401 && token && token === getToken()) {
    clearSession();
    window.dispatchEvent(new Event("admin-session-expired"));
  }
  return result;
};
