import "./FormTable.css";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faFloppyDisk,
  faPenToSquare,
  faTrash,
  faX,
} from "@fortawesome/free-solid-svg-icons";
import { useEffect, useState } from "react";
import { formatearPrecio } from "../../utils/productUtil";

function FormTable({
  headers = [],
  data = [],
  handleDelete,
  handleSave,
  setForm,
  isEditable = true,
}) {
  const [isEditing, setIsEditing] = useState(false);
  const [tempData, setTempData] = useState(data);
  const [selectedId, setSelectedId] = useState(null);

  const handleEdit = () => {
    if (selectedId === null) return;
    setIsEditing(true);
  };

  const handleCancel = () => {
    setSelectedId(null);
  };

  useEffect(() => {
    if (selectedId === null) setIsEditing(false);
  }, [selectedId]);

  useEffect(() => {
    setTempData(data);
  }, [data]);

  const handleTempChange = (id, newValue) => {
    setTempData((prev) =>
      prev.map((row) =>
        row.elementoID === id
          ? { ...row, valor: newValue === "" ? 0 : newValue }
          : row
      )
    );
  };

  const handleTableDelete = (elementoID) => {
    setForm((prev) => {
      return {
        ...prev,
        detalles: prev.detalles.filter(
          (detalle) => detalle.elementoID !== elementoID
        ),
      };
    });

    handleDelete?.(elementoID);
    setSelectedId(null);
  };

  const handleTableSave = (updatedRows) => {
    const parsedRows = updatedRows.map((r) => ({
      ...r,
      valor: Number(r.valor) || 0,
    }));

    setForm((prev) => ({
      ...prev,
      detalles: parsedRows,
    }));

    handleSave?.(selectedId);
    setSelectedId(null);
  };

  const tieneValoresEditables = data.some(
    (row) => row.valor !== undefined && row.valor !== null
  );

  const total = data.some((r) => r.subtotal2)
    ? data.reduce((acc, r) => acc + (parseFloat(r.subtotal2) || 0), 0)
    : 0;

  return (
    <div className="form-table">
      <div className="form-table-options">
        <div className="table-option-actions">
          {isEditable && (
            <>
              {tieneValoresEditables && (
                <button
                  type="button"
                  className="table-edit"
                  onClick={handleEdit}
                  style={{
                    backgroundColor: selectedId ? "#00b115" : "#ccc",
                    cursor: selectedId ? "pointer" : "initial",
                  }}
                >
                  <FontAwesomeIcon icon={faPenToSquare} /> Editar
                </button>
              )}

              <button
                type="button"
                className="table-delete"
                onClick={() => handleTableDelete(selectedId)}
                style={{
                  backgroundColor: selectedId ? "#c50c0f" : "#ccc",
                  cursor: selectedId ? "pointer" : "initial",
                }}
              >
                <FontAwesomeIcon icon={faTrash} /> Borrar
              </button>
            </>
          )}
        </div>
      </div>
      <div className="table-wrapper">
        <table>
          <thead>
            <tr>
              {headers.map((head, index) => (
                <th key={index}>{head}</th>
              ))}
            </tr>
          </thead>
          <tbody>
            {data.length > 0 ? (
              <>
                {data.map((row, index) => (
                  <tr
                    key={row.elementoID}
                    className={`${
                      selectedId === row.elementoID ? "selected" : ""
                    }`}
                  >
                    <td
                      onClick={() => {
                        if (selectedId == row.elementoID) {
                          setSelectedId(null);
                        } else {
                          setSelectedId(row.elementoID);
                        }
                      }}
                    >
                      {index + 1}
                    </td>
                    <td>{row.nombre}</td>
                    {row.valor != null && row.valor !== "" && (
                      <td>
                        {isEditing && selectedId === row.elementoID ? (
                          <input
                            type="number"
                            value={
                              tempData.find(
                                (r) => r.elementoID === row.elementoID
                              )?.valor ?? row.valor
                            }
                            onChange={(e) =>
                              handleTempChange(row.elementoID, e.target.value)
                            }
                          />
                        ) : (
                          row.valor
                        )}
                      </td>
                    )}
                    {Object.entries(row)
                      .filter(
                        ([key]) =>
                          ![
                            "elementoID",
                            "nombre",
                            "valor",
                            "precioFinal",
                            "promocionID",
                            "stock",
                            "id",
                          ].includes(key)
                      )
                      .map(([key, value]) => (
                        <td key={key}>
                          {typeof value === "number"
                            ? formatearPrecio(value)
                            : String(value)}
                        </td>
                      ))}
                  </tr>
                ))}

                {total > 0 && (
                  <tr
                    style={{
                      position: "sticky",
                      bottom: "0",
                      zIndex: "1",
                      backgroundColor: "#fff",
                    }}
                  >
                    <td
                      colSpan={headers.length - 1}
                      style={{ textAlign: "right", fontWeight: "bold" }}
                    >
                      Total:
                    </td>
                    <td style={{ fontWeight: "bold" }}>
                      {formatearPrecio(total)}
                    </td>
                  </tr>
                )}
              </>
            ) : (
              <tr>
                <td colSpan={headers.length}>No hay datos</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      {isEditing && (
        <div className="table-option-save">
          <button
            type="button"
            className="table-save"
            onClick={() => handleTableSave(tempData)}
          >
            <FontAwesomeIcon icon={faFloppyDisk} /> Guardar
          </button>
          <button type="button" className="table-cancel" onClick={handleCancel}>
            <FontAwesomeIcon icon={faX} />
            Cancelar
          </button>
        </div>
      )}
    </div>
  );
}

export default FormTable;
