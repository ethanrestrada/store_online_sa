import { useState } from "react";
import "./ObjectInfoTable.css";

function ObjectInfoTable({ headers = [], data = [] }) {
  const [selectedId, setSelectedId] = useState(null);

  return (
    <div className="view-table">
      <div className="view-table-wrapper">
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
              data.map((row, index) => (
                <tr
                  key={row.id}
                  className={`${selectedId === row.id ? "selected" : ""}`}
                >
                  <td
                    onClick={() => {
                      if (selectedId == row.id) {
                        setSelectedId(null);
                      } else {
                        setSelectedId(row.id);
                      }
                    }}
                  >
                    {index + 1}
                  </td>
                  {Object.keys(row)
                    .slice(1)
                    .map((k) => (
                      <td key={k}>{row[k]}</td>
                    ))}
                </tr>
              ))
            ) : (
              <tr>
                <td colSpan={headers.length}>
                  No hay inventario en otra sucursal
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}

export default ObjectInfoTable;
