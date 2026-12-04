import { getEmployeeSession } from "@store/auth";
import { useLocation, useNavigate } from "react-router-dom";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faGrip,
  faChevronLeft,
  faBars,
  faBoxOpen,
  faTags,
  faCashRegister,
  faUserGroup,
  faTrademark,
  faClipboardList,
  faGear,
  faUsers,
  faTruck,
} from "@fortawesome/free-solid-svg-icons";
import logoIcon from "../../assets/logo.png";
import "./SideBar.css";

function SideBar({ isCollapse, setIsCollapse }) {
  const navigate = useNavigate();
  const location = useLocation();
  const isActive = (path) => location.pathname.includes(path);

  const session = getEmployeeSession();

  const handleCollapse = () => setIsCollapse((prev) => !prev);

  return (
    <>
      <nav className="site-nav">
        <button className="sidebar-toggle" onClick={handleCollapse}>
          <span>
            <FontAwesomeIcon icon={faBars} />
          </span>
        </button>
      </nav>
      <aside className={`sidebar ${isCollapse ? "collapse" : ""}`}>
        <header className="sidebar-header">
          <img src={logoIcon} alt="Logo" className="header-logo" />{" "}
          <button className="sidebar-toggle" onClick={handleCollapse}>
            <span>
              <FontAwesomeIcon icon={faChevronLeft} />
            </span>
          </button>
        </header>
        <div className="sidebar-content">
          <ul className="menu-list">
            {session && (
              <li className="menu-item" onClick={() => navigate("/dashboard")}>
                <a
                  className={`menu-link ${
                    isActive("/dashboard") ? "active" : ""
                  }`}
                >
                  <FontAwesomeIcon icon={faGrip} />
                  <span className="menu-label">Dashboard</span>
                </a>
              </li>
            )}
            <li className="menu-item" onClick={() => navigate("/categorias")}>
              <a className={`menu-link ${isActive("/categorias") ? "active" : ""}`}><FontAwesomeIcon icon={faTags} /><span className="menu-label">Categorías</span></a>
            </li>
            {session?.isAdministrator && <li className="menu-item" onClick={() => navigate("/sucursales")}>
              <a className={`menu-link ${isActive("/sucursales") ? "active" : ""}`}><FontAwesomeIcon icon={faBoxOpen} /><span className="menu-label">Sucursales</span></a>
            </li>}
            <li className="menu-item" onClick={() => navigate("/productos")}>
              <a
                className={`menu-link ${
                  isActive("/productos") ? "active" : ""
                }`}
              >
                <FontAwesomeIcon icon={faBoxOpen} />
                <span className="menu-label">Productos</span>
              </a>
            </li>
            <li className="menu-item" onClick={() => navigate("/promociones")}>
              <a
                className={`menu-link ${
                  isActive("/promociones") ? "active" : ""
                }`}
              >
                <FontAwesomeIcon icon={faTags} />
                <span className="menu-label">Promociones</span>
              </a>
            </li>
            <li className="menu-item" onClick={() => navigate("/ventas")}>
              <a className={`menu-link ${isActive("/ventas") ? "active" : ""}`}>
                <FontAwesomeIcon icon={faCashRegister} />
                <span className="menu-label">Ventas</span>
              </a>
            </li>
            <li className="menu-item" onClick={() => navigate("/pedidos")}>
              <a className={`menu-link ${isActive("/pedidos") ? "active" : ""}`}>
                <FontAwesomeIcon icon={faCashRegister} />
                <span className="menu-label">Pedidos</span>
              </a>
            </li>
            <li className="menu-item" onClick={() => navigate("/cotizaciones")}>
              <a className={`menu-link ${isActive("/cotizaciones") ? "active" : ""}`}>
                <FontAwesomeIcon icon={faClipboardList} />
                <span className="menu-label">Cotizaciones</span>
              </a>
            </li>
            {session && (
              <li className="menu-item" onClick={() => navigate("/traslados")}>
                <a
                  className={`menu-link ${
                    isActive("/traslados") ? "active" : ""
                  }`}
                >
                  <FontAwesomeIcon icon={faTruck} />
                  <span className="menu-label">Traslados</span>
                </a>
              </li>
            )}
            <li className="menu-item" onClick={() => navigate("/clientes")}>
              <a
                className={`menu-link ${isActive("/clientes") ? "active" : ""}`}
              >
                <FontAwesomeIcon icon={faUserGroup} />
                <span className="menu-label">Clientes</span>
              </a>
            </li>
            {session && (
              <li className="menu-item" onClick={() => navigate("/marcas")}>
                <a
                  className={`menu-link ${isActive("/marcas") ? "active" : ""}`}
                >
                  <FontAwesomeIcon icon={faTrademark} />
                  <span className="menu-label">Marcas</span>
                </a>
              </li>
            )}
            {session?.isAdministrator && (
              <li className="menu-item" onClick={() => navigate("/usuarios")}>
                <a
                  className={`menu-link ${
                    isActive("/usuarios") ? "active" : ""
                  }`}
                >
                  <FontAwesomeIcon icon={faUsers} />
                  <span className="menu-label">Usuarios</span>
                </a>
              </li>
            )}
            <li className="menu-item" onClick={() => navigate("/logs")}>
              <a className={`menu-link ${isActive("/logs") ? "active" : ""}`}>
                <FontAwesomeIcon icon={faClipboardList} />
                <span className="menu-label">Logs</span>
              </a>
            </li>
            {/* <li className="menu-item" onClick={() => navigate("/backup")}>
              <a className={`menu-link ${isActive("/backup") ? "active" : ""}`}>
                <FontAwesomeIcon icon={faDatabase} />
                <span className="menu-label">Backup</span>
              </a>
            </li> */}
            <li
              className="menu-item"
              onClick={() => navigate("/configuracion")}
            >
              <a
                className={`menu-link ${
                  isActive("/configuracion") ? "active" : ""
                }`}
              >
                <FontAwesomeIcon icon={faGear} />
                <span className="menu-label">Configuración</span>
              </a>
            </li>
          </ul>
        </div>
      </aside>
    </>
  );
}

export default SideBar;
