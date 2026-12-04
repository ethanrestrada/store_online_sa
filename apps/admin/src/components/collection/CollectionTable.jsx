import { faEllipsisVertical } from "@fortawesome/free-solid-svg-icons";
import "./CollectionTable.css";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";

function CollectionTable({
  headers = [],
  data = [],
  pageNumber = 1,
  pageSize = 10,
  onToggle,
  isBusy = false,
}) {
  const [openRowIndex, setOpenRowIndex] = useState(null);
  const navigate = useNavigate();
  const tableRef = useRef(null);

  useEffect(() => {
    const handleClickOutside = (event) => {
      const isInsideRowActions = event.target.closest(".row-actions");
      const isPointsIcon = event.target.closest(".points-icon");

      if (!isInsideRowActions && !isPointsIcon) {
        setOpenRowIndex(null);
      }
    };

    document.addEventListener("click", handleClickOutside);
    return () => {
      document.removeEventListener("click", handleClickOutside);
    };
  }, []);

  const toggleRowActions = (index) => {
    setOpenRowIndex((prevIndex) => (prevIndex === index ? null : index));
  };

  return (
    <div className="collection-table" role="region" tabIndex="0">
      <table ref={tableRef}>
        <thead>
          <tr>
            {headers.map((head, index) => (
              <th key={index}>{head}</th>
            ))}
          </tr>
        </thead>
        <tbody>
          {data.length > 0 ? (
            data.map((row, rowIndex) => {
              const { object, ...rest } = row;
              const globalIndex = (pageNumber - 1) * pageSize + rowIndex + 1;
              return (
                <tr key={rowIndex}>
                  <td>{globalIndex}</td>
                  <td>
                    <div className="collection-object-info">
                      {object.img && <img
                        src={object.img}
                        alt={object.nombre}
                        className="collection-object-img"
                      />}
                      <div>
                        <strong className="collection-object-name">
                          {object.nombre}
                        </strong>
                        {object.subtitle && (
                          <p className="collection-object-subtitle">
                            {object.subtitle}
                          </p>
                        )}
                      </div>
                    </div>
                  </td>

                  {Object.entries(rest).map(([key, value]) => (
                    <td key={key}>
                      <span>{value}</span>
                    </td>
                  ))}
                  <td className="collection-object-actions">
                    <FontAwesomeIcon
                      icon={faEllipsisVertical}
                      className="points-icon"
                      onClick={() => toggleRowActions(rowIndex)}
                    />
                    {openRowIndex === rowIndex && (
                      <div className="row-actions">
                        <button
                          onClick={() =>
                            navigate(`${location.pathname}/${object.id}`)
                          }
                        >
                          Ver más
                        </button>
                        <button
                          onClick={() =>
                            navigate(`${location.pathname}/${object.id}/edit`)
                          }
                        >
                          Editar
                        </button>
                        {onToggle && typeof object.active === "boolean" && <button disabled={isBusy}
                          onClick={() => { setOpenRowIndex(null); onToggle(object); }}>
                          {object.active ? "Desactivar" : "Activar"}
                        </button>}
                      </div>
                    )}
                  </td>
                </tr>
              );
            })
          ) : (
            <tr>
              <td colSpan={headers.length}>No hay datos</td>
            </tr>
          )}
        </tbody>
      </table>
      <div style={{ height: "75px" }}></div>
    </div>
  );
}

export default CollectionTable;
