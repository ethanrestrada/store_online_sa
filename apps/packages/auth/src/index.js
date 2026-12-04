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
    const claims = token ? jwtDecode(token) : null;
    if (!claims || !Number.isFinite(claims.exp) || claims.exp <= now) {
      clearSession(storage);
      return false;
    }
    return true;
  } catch {
    clearSession(storage);
    return false;
  }
}

// Navigation hints only; authorization is enforced by the API.
export function getEmployeeSession(storage = localStorage, now = Date.now() / 1000) {
  try {
    const claims = jwtDecode(getToken(storage));
    const id = Number(claims.sub);
    const branchId = Number(claims.branch_id);
    if (claims.actor_type !== "employee" || !Number.isFinite(claims.exp) ||
        claims.exp <= now || !Number.isSafeInteger(id) || id <= 0 ||
        !Number.isSafeInteger(branchId) || branchId <= 0 ||
        !["administrador", "gerente"].includes(claims.role)) return null;
    return { id, branchId, role: claims.role, isAdministrator: claims.role === "administrador" };
  } catch {
    return null;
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
