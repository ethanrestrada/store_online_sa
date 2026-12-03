import { faDatabase, faSignOut } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { useNavigate } from "react-router-dom";
import "./Configuracion.css";
import { useStartBackupMutation } from "../api/backupApi";
import { useState } from "react";
import SuccessMessage from "../components/SuccessMessage";
import IconModal from "../components/IconModal";
import FormLoader from "../components/FormLoader";

function Configuracion() {
  const user = JSON.parse(localStorage.getItem("user"));
  const navigate = useNavigate();

  const [isSuccess, setIsSuccess] = useState(false);
  const [showModal, setShowModal] = useState(false);
  const [modalMessage, setModalMessage] = useState("");
  const [isLoadingAction, setIsLoadingAction] = useState(false);

  const [startBackup] = useStartBackupMutation();

  const handleClick = () => {
    localStorage.removeItem("user");
    localStorage.removeItem("token");
    navigate("/login");
  };

  const handleBackup = () => {
    try {
      setIsLoadingAction(true);
      startBackup().unwrap();
      setIsSuccess(true);
    } catch {
      setModalMessage("Ocurrió un error al crear el backup");
    } finally {
      setIsLoadingAction(false);
    }
  };

  return (
    <>
      <div className="configuracion-container">
        <div className="configuracion-card">
          <div className="configuracion-left">
            <h1>Mis datos de usuario</h1>

            <div className="usuario-foto">
              <img
                src={user.imagenUrl}
                alt="No disponible"
                className="usuario-img"
              />
            </div>

            <div className="usuario-info">
              <div className="usuario-dato">
                <strong>Nombre:</strong>
                <span>{user.nombre}</span>
              </div>
              <div className="usuario-dato">
                <strong>Rol:</strong>
                <span>{user.rol.nombre}</span>
              </div>
              <div className="usuario-dato">
                <strong>Email:</strong>
                <span>{user.email}</span>
              </div>
              <div className="usuario-dato">
                <strong>Sucursal:</strong>
                <span>{user.sucursal.nombre}</span>
              </div>
            </div>
          </div>

          <div className="configuracion-right">
            <div>
              <h2>Información de sesión</h2>
              <button
                type="button"
                className="btn-backup"
                onClick={handleClick}
              >
                <FontAwesomeIcon icon={faSignOut} /> Cerrar sesión
              </button>
            </div>
            <div>
              <h2>Respaldo de datos</h2>
              <button
                type="button"
                className="btn-backup"
                onClick={handleBackup}
              >
                <FontAwesomeIcon icon={faDatabase} /> Ejecutar backup
              </button>
            </div>
          </div>
        </div>
      </div>
      {isLoadingAction && <FormLoader />}
      {showModal && (
        <IconModal
          title="Error al guardar"
          variant="error"
          onClose={() => setShowModal(false)}
          message={modalMessage}
        />
      )}
      {isSuccess && <SuccessMessage onClose={() => setIsSuccess(false)} />}
    </>
  );
}

export default Configuracion;
