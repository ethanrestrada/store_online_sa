import { faArrowLeft } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { Link } from "react-router-dom";
import ObjectInfoTable from "./ObjectInfoTable";
import "./ObjectInfo.css";

function InfoFields({ fields = [] }) {
  return (
    <div className="main-fields">
      {fields.map((row, rowIndex) => (
        <div
          key={rowIndex}
          className={`main-field-row ${row.length === 1 ? "alone" : ""}`}
        >
          {row.map((field, index) => (
            <div
              key={index}
              className={`field-row-info ${index === 1 ? "right" : ""}`}
            >
              <span>
                <b>{field.label}</b>
              </span>
              <span>{field.value}</span>
            </div>
          ))}
        </div>
      ))}
    </div>
  );
}

function ObjectInfo({
  title = "",
  fields = [],
  imagen = null,
  headers = [],
  data = [],
}) {
  const basePath = "/" + location.pathname.split("/")[1];

  return (
    <div className="view-container">
      <div className="object-form-header">
        <Link to={basePath}>
          <FontAwesomeIcon icon={faArrowLeft} /> Regresar a la lista
        </Link>
        <h1>{title}</h1>
      </div>
      <div className="view-container-main">
        <div className="view-container-content">
          <div className="view-content">
            <div className="main-title">
              <h2>Información principal</h2>
            </div>
            <InfoFields fields={fields} />
            {data.length > 0 && (
              <ObjectInfoTable headers={headers} data={data} />
            )}
          </div>
        </div>
        {imagen && (
          <div className="view-main-img">
            <div className="img-container">
              <span>Imagen de {title}</span>
              <div className="image-preview">
                <img
                  src={imagen || "https://placehold.co/200"}
                  // src={"https://placehold.co/200"}
                  alt={`Imagen de ${title}`}
                />
              </div>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default ObjectInfo;
