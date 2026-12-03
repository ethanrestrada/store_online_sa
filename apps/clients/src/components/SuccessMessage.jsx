import { faCircleCheck } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import "./SuccessMessage.css";
import { useEffect, useState } from "react";

function SuccessMessage({
  onClose,
  title = "Añadido al carrito correctamente.",
}) {
  const [closing, setClosing] = useState(false);

  useEffect(() => {
    const timer = setTimeout(() => setClosing(true), 3000);
    return () => clearTimeout(timer);
  }, []);

  const handleAnimationEnd = () => {
    if (closing) onClose?.();
  };

  return (
    <div
      className={`success-message ${closing ? "cerrar" : "abrir"}`}
      onAnimationEnd={handleAnimationEnd}
    >
      <FontAwesomeIcon icon={faCircleCheck} className="success-message-icon" />
      <span>{title}</span>
    </div>
  );
}

export default SuccessMessage;
