import { Navigate } from "react-router-dom";
import { clearSession, getEmployeeSession, getToken } from "@store/auth";
import { Fragment, useEffect, useRef, useState } from "react";
import { resetApiCaches } from "../api/store";

function ProtectedRoute({ children, administratorOnly = false }) {
  const [token, setToken] = useState(getToken);
  const previousToken = useRef(token);
  const session = getEmployeeSession();
  useEffect(() => {
    const refresh = () => setToken(getToken());
    const expired = () => setToken(null);
    const interval = setInterval(() => {
      if (!getEmployeeSession()) setToken(null);
    }, 1000);
    window.addEventListener("storage", refresh);
    window.addEventListener("admin-session-expired", expired);
    return () => {
      clearInterval(interval);
      window.removeEventListener("storage", refresh);
      window.removeEventListener("admin-session-expired", expired);
    };
  }, []);
  useEffect(() => {
    // A changed account must not reuse cached responses from the previous token.
    if (previousToken.current !== token || !getEmployeeSession()) resetApiCaches();
    previousToken.current = token;
    if (!getEmployeeSession()) clearSession();
  }, [token]);
  if (!session || !token) return <Navigate to="/login" replace />;
  if (administratorOnly && !session.isAdministrator) return <Navigate to="/dashboard" replace />;
  return <Fragment key={token}>{children}</Fragment>;
}

export default ProtectedRoute;
