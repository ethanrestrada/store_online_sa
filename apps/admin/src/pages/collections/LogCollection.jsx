import { useGetLogsQuery } from "../../api/logsApi";
import SelectMenu from "../../components/form/SelectMenu";
import Loader from "../../components/Loader";
import {
  initialFilter,
  // buildRow,
  filtroRapido,
  headers,
  ordenarPor,
  formatearFecha,
} from "../../utils/logUtil";
import "../../components/collection/Collection.css";

import { useEffect, useState } from "react";
import {
  faCircleArrowLeft,
  faCircleArrowRight,
} from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";

function LogCollection() {
  const [filtros, setFiltros] = useState(initialFilter);
  const [isReset, setIsReset] = useState(false);

  const {
    data = {
      items: [],
      totalCount: 0,
      pageNumber: 1,
      pageSize: 10,
      totalPages: 1,
    },
    isLoading,
  } = useGetLogsQuery(filtros, { refetchOnMountOrArgChange: true });

  useEffect(() => {
    if (isReset) setIsReset(false);
  }, [isReset]);

  const handleResetFilters = () => {
    setFiltros(initialFilter);
    setIsReset(true);
  };

  const filtersConfig = [
    {
      label: "Filtrar por",
      key: "filtro",
      options: filtroRapido,
    },
    {
      label: "Ordenar por",
      key: "orderBy",
      options: ordenarPor,
    },
  ];

  return (
    <div className="collection">
      <div className="collection-header">
        <div className="collection-header-title">
          <h2>Logs del sistema</h2>
        </div>
      </div>

      <div className="collection-filter">
        {filtersConfig.map((filter) => (
          <div key={filter.key} className="filter-group">
            <span>{filter.label}</span>
            <SelectMenu
              options={filter.options}
              onChange={(value) =>
                setFiltros((prev) => ({
                  ...prev,
                  [filter.key]: value,
                  pageNumber: 1,
                }))
              }
              isReset={isReset}
            />
          </div>
        ))}
        <div className="reset-filter">
          <button onClick={handleResetFilters}>Limpiar filtros</button>
        </div>
      </div>
      <div className="collection-content">
        {isLoading ? (
          <Loader />
        ) : (
          <div className="collection-table" role="region" tabIndex="0">
            <table>
              <thead>
                <tr>
                  {headers.map((head, index) => (
                    <th key={index}>{head}</th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {data.items.length > 0 ? (
                  data.items.map((log, index) => {
                    const globalIndex =
                      (filtros.pageNumber - 1) * filtros.pageSize + index + 1;

                    return (
                      <tr key={index}>
                        <td>{globalIndex}</td>
                        <td>{log.accion}</td>
                        <td>{formatearFecha(log.fecha)}</td>
                        <td>{log.observacion}</td>
                        <td>{log.realizadoPor}</td>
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
          </div>
        )}
      </div>
      <div className="collection-nav">
        <button
          disabled={filtros.pageNumber === 1}
          onClick={() =>
            setFiltros((prev) => ({ ...prev, pageNumber: prev.pageNumber - 1 }))
          }
        >
          <FontAwesomeIcon icon={faCircleArrowLeft} />
          <span>Prev</span>
        </button>

        {data.totalCount > 0 ? (
          <span>
            Mostrando del {(data.pageNumber - 1) * data.pageSize + 1} al{" "}
            {Math.min(data.pageNumber * data.pageSize, data.totalCount)}
          </span>
        ) : (
          <span>No hay registros</span>
        )}

        <button
          disabled={filtros.pageNumber === data.totalPages}
          onClick={() =>
            setFiltros((prev) => ({ ...prev, pageNumber: prev.pageNumber + 1 }))
          }
        >
          <span>Sig</span>
          <FontAwesomeIcon icon={faCircleArrowRight} />
        </button>
      </div>
    </div>
  );
}

export default LogCollection;
