import { useSyncExternalStore } from "react";
import { getCustomerId, getToken } from "@store/auth";

const subscribe = callback => {
  window.addEventListener("storage", callback);
  window.addEventListener("customer-session-changed", callback);
  return () => {
    window.removeEventListener("storage", callback);
    window.removeEventListener("customer-session-changed", callback);
  };
};
export default function useCustomerId() {
  const token = useSyncExternalStore(subscribe, getToken, getToken);
  return token ? getCustomerId() : null;
}
