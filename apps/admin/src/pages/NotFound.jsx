import { faBug } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import "./NotFound.css";

function NotFound() {
  return (
    <div className="not-found">
      <FontAwesomeIcon icon={faBug} className="nf-icon" />
      <div className="not-found-message">
        <h1>404</h1>
        <span>Lo sentimos... página no encontrada :(</span>
      </div>
    </div>
  );
}

export default NotFound;
