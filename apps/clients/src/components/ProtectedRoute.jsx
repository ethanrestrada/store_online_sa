import { getCustomerId } from "@store/auth";

function ProtectedRoute({ children }) {
  getCustomerId();
  return children;
}

export default ProtectedRoute;
