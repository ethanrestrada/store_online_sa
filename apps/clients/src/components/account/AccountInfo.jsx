import { endCustomerSession } from "../../utils/customerSession";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import "./AccountInfo.css";
import { faSignOut } from "@fortawesome/free-solid-svg-icons";
import { Link, Navigate, useNavigate } from "react-router-dom";
import { useEffect } from "react";
import { useDispatch } from "react-redux";
import { getCustomerId } from "@store/auth";
import { useGetClienteQuery } from "../../api/clientesApi";
import Loader from "../Loader";

function AccountInfo() {
  const navigate = useNavigate();
  const dispatch = useDispatch();
  const clienteID = getCustomerId();
  const { currentData: cliente, isFetching, error, refetch } = useGetClienteQuery(clienteID, {
    skip: !clienteID,
    refetchOnMountOrArgChange: true,
  });
  const invalidSession = [401, 403, 404].includes(error?.status);

  useEffect(() => {
    if (invalidSession) {
      endCustomerSession(dispatch);
    }
  }, [invalidSession, dispatch]);

  const handleClick = () => {
    endCustomerSession(dispatch);
    navigate("/login", { replace: true });
  };

  if (!clienteID || invalidSession) return <Navigate to="/login" replace />;
  if (isFetching) return <Loader />;
  if (error || !cliente) return (
    <div role="alert">
      <p>No se pudo cargar tu perfil.</p>
      <button type="button" onClick={refetch}>Intentar nuevamente</button>
      <button type="button" onClick={handleClick}>Cerrar sesión</button>
    </div>
  );

  return (
    <div className="configuracion-container">
      <div className="configuracion-card">
        <div className="configuracion-left">
          <h1>Información del cliente</h1>
            <Link to="/mis-pedidos">Mis pedidos</Link> · <Link to="/cotizaciones">Mis cotizaciones</Link>

          <div className="usuario-foto">
            <img
              src="https://nwsuezrjwffiuaftiwhj.supabase.co/storage/v1/object/public/iamges/usuarios/user.svg"
              alt="Cliente"
              className="usuario-img"
            />
          </div>

          <div className="usuario-info">
            <div className="usuario-dato">
              <strong> Nombre:</strong>
              <span>{cliente.nombre}</span>
            </div>
            <div className="usuario-dato">
              <strong> Email:</strong>
              <span>{cliente.email}</span>
            </div>
            <div className="usuario-dato">
              <strong> Dirección:</strong>
              <span>{cliente.direccion}</span>
            </div>
            <div className="usuario-dato">
              <strong> Teléfono:</strong>
              <span>{cliente.telefono || "No registrado"}</span>
            </div>
          </div>
        </div>
        <div className="configuracion-right">
          <div>
            <h2>Información de sesión</h2>
            <button type="button" className="btn-backup" onClick={handleClick}>
              <FontAwesomeIcon icon={faSignOut} /> Cerrar sesión
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}

export default AccountInfo;
