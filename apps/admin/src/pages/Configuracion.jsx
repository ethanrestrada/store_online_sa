import { faDatabase, faSignOut } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { useNavigate } from "react-router-dom";
import "./Configuracion.css";
import { useStartBackupMutation } from "../api/backupApi";
import { useState } from "react";
import SuccessMessage from "../components/SuccessMessage";
import IconModal from "../components/IconModal";
import FormLoader from "../components/FormLoader";
import { clearSession, getEmployeeSession } from "@store/auth";
import { resetApiCaches } from "../api/store";
import { useGetPerfilQuery } from "../api/usuariosApi";

function Configuracion() {
  const session = getEmployeeSession();
  const { data: user, isLoading, isError, error, refetch } = useGetPerfilQuery(undefined, {
    refetchOnMountOrArgChange: true,
  });
  const navigate = useNavigate();

  const [isSuccess, setIsSuccess] = useState(false);
  const [showModal, setShowModal] = useState(false);
  const [modalMessage, setModalMessage] = useState("");
  const [isLoadingAction, setIsLoadingAction] = useState(false);

  const [startBackup] = useStartBackupMutation();

  const handleClick = () => {
    clearSession();
    resetApiCaches();
    navigate("/login", { replace: true });
  };

  const handleBackup = async () => {
    if (!session?.isAdministrator || isLoadingAction) return;
    setIsSuccess(false);
    setShowModal(false);
    try {
      setIsLoadingAction(true);
      await startBackup().unwrap();
      setIsSuccess(true);
    } catch (err) {
      setModalMessage(err.data?.mensaje || "No se pudo completar el respaldo. Compruebe el resultado antes de volver a intentarlo.");
      setShowModal(true);
    } finally {
      setIsLoadingAction(false);
    }
  };

  if (isLoading) return <FormLoader />;
  if (isError || !user) return (
    <div role="alert">
      <p>{error?.status === 401 ? "La sesión ha vencido. Inicie sesión nuevamente." : "No se pudo consultar el perfil."}</p>
      <button onClick={refetch}>Reintentar</button>
      <button onClick={handleClick}>Cerrar sesión</button>
    </div>
  );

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
                <span>{user.rol?.nombre}</span>
              </div>
              <div className="usuario-dato">
                <strong>Email:</strong>
                <span>{user.email}</span>
              </div>
              <div className="usuario-dato">
                <strong>Sucursal:</strong>
                <span>{user.sucursal?.nombre}</span>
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
            {session?.isAdministrator && <div>
              <h2>Respaldo de datos</h2>
              <button
                type="button"
                className="btn-backup"
                onClick={handleBackup}
                disabled={isLoadingAction}
              >
                <FontAwesomeIcon icon={faDatabase} /> Ejecutar backup
              </button>
            </div>}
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
      {isSuccess && <SuccessMessage message="Respaldo generado y almacenado correctamente." onClose={() => setIsSuccess(false)} />}
    </>
  );
}

export default Configuracion;
