import { useState } from "react";

// Each application supplies its existing Modal.css to preserve its presentation.
export default function Modal({ title, children, onClose, acceptButton, handleAccept }) {
  const [closing, setClosing] = useState(false);

  return (
    <div
      className={`modal ${closing ? "cerrar" : "abrir"}`}
      onAnimationEnd={() => {
        if (closing) onClose?.();
      }}
    >
      <div className="modal-header"><p>{title}</p></div>
      <div className="modal-body">{children}</div>
      <div className="modal-footer">
        <button onClick={() => setClosing(true)}>Cerrar</button>
        {acceptButton && <button onClick={handleAccept}>Aceptar</button>}
      </div>
    </div>
  );
}
