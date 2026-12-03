import { Navigate } from "react-router-dom";
import { hasValidSession } from "@store/auth";

function ProtectedRoute({ children }) {
  if (!hasValidSession()) return <Navigate to="/login" />;
  return children;
}

export default ProtectedRoute;
