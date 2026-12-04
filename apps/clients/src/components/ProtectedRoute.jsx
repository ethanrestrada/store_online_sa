import { Fragment, useEffect, useRef } from "react";
import { useDispatch } from "react-redux";
import { getCustomerId } from "@store/auth";
import useCustomerId from "../hooks/useCustomerId";
import { notifyCustomerSession, resetCustomerCaches } from "../utils/customerSession";

function ProtectedRoute({ children }) {
  const customerId = useCustomerId();
  const previous = useRef(customerId);
  const dispatch = useDispatch();
  useEffect(() => {
    if (previous.current !== customerId) resetCustomerCaches(dispatch);
    previous.current = customerId;
  }, [customerId, dispatch]);
  useEffect(() => {
    const timer = setInterval(() => {
      if (customerId && !getCustomerId()) notifyCustomerSession();
    }, 1000);
    return () => clearInterval(timer);
  }, [customerId]);
  return <Fragment key={customerId || "guest"}>{children}</Fragment>;
}

export default ProtectedRoute;
