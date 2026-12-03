import { jwtDecode } from "jwt-decode";

export function getToken(storage = localStorage) {
  return storage.getItem("token");
}

export function clearSession(storage = localStorage) {
  storage.removeItem("token");
  storage.removeItem("user");
}

// This checks client session expiry only. The backend verifies tokens and permissions.
export function hasValidSession(storage = localStorage, now = Date.now() / 1000) {
  const token = getToken(storage);
  try {
    if (!token || jwtDecode(token).exp < now) {
      clearSession(storage);
      return false;
    }
    return true;
  } catch {
    clearSession(storage);
    return false;
  }
}

// For storefront navigation only; the API verifies identity and permissions.
export function getCustomerId(storage = localStorage, now = Date.now() / 1000) {
  if (!hasValidSession(storage, now)) return null;
  const claims = jwtDecode(getToken(storage));
  const id = Number(claims.sub);
  if (claims.actor_type !== "customer" || !Number.isFinite(claims.exp) ||
      claims.exp <= now || !Number.isSafeInteger(id) || id <= 0) {
    clearSession(storage);
    return null;
  }
  return id;
}
