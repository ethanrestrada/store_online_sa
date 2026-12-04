import { useEffect, useState } from "react";
import CollectionTable from "./CollectionTable";
import "./Collection.css";
import Loader from "../Loader";
import FormControl from "../form/FormControl";
import SelectMenu from "../form/SelectMenu";
import {
  faCircleArrowLeft,
  faCircleArrowRight,
} from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import { useNavigate } from "react-router-dom";
import { getEmployeeSession } from "@store/auth";
import { useToggleEntityMutation } from "../../api/mantenimientoApi";
import { canMaintain } from "../../utils/maintenanceWorkflow";

function Collection({
  title,
  filtros,
  setFiltros,
  initialFilter,
  fetchQuery,
  filtersConfig = [],
  headers = [],
  buildRow,
}) {
  const [isReset, setIsReset] = useState(false);
  const navigate = useNavigate();
  const [toggleEntity, toggleStatus] = useToggleEntityMutation();
  const [actionMessage, setActionMessage] = useState("");
  const [actionError, setActionError] = useState("");
  const entity = location.pathname.split("/")[1];
  const permitted = canMaintain(entity, getEmployeeSession());

  const {
    currentData: data = {
      items: [],
      totalCount: 0,
      pageNumber: 1,
      pageSize: 10,
      totalPages: 1,
    },
    isFetching,
    isError,
    refetch,
  } = fetchQuery(filtros, { refetchOnMountOrArgChange: true });

  const toggle = async object => {
    setActionMessage(""); setActionError("");
    try {
      await toggleEntity({ entity, id: object.id, active: !object.active }).unwrap();
      try { await refetch().unwrap(); }
      catch { setActionError("Estado guardado, pero no se pudo actualizar la lista. Reintente la consulta."); return; }
      setActionMessage(object.active ? "Registro desactivado." : "Registro activado.");
    } catch (err) { setActionError(err.data?.mensaje || "No se pudo cambiar el estado."); }
  };

  useEffect(() => {
    if (isReset) setIsReset(false);
  }, [isReset]);

  const handleSearch = (event) => {
    event.preventDefault();
    const value = event.target.search.value || "";
    setFiltros((prev) => ({ ...prev, busqueda: value, pageNumber: 1 }));
  };

  const handleResetFilters = () => {
    setFiltros(initialFilter);
    setIsReset(true);
  };

  return (
    <div className="collection">
      {actionMessage && <p role="status">{actionMessage}</p>}
      {(actionError || isError) && <p role="alert">{actionError || "No se pudo cargar la lista."} <button onClick={refetch}>Reintentar</button></p>}
      <div className="collection-header">
        <div className="collection-header-title">
          <h2>{title}</h2>
          <span>{`${data.totalCount} ${title.toLowerCase()}`} registrados</span>
        </div>
        <button
          className="collection-new"
          onClick={() => navigate(`${location.pathname}/new`)}
        >
          Agregar nuevo
        </button>
      </div>

      <div className="collection-filter">
        <div className="filter-search">
          <div className="filter-search">
            <form onSubmit={handleSearch}>
              <FormControl
                iconName="search"
                type="search"
                placeholder="Buscar..."
                label="Buscar registro"
                name="search"
              />
            </form>
          </div>
        </div>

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
        {isError ? null : isFetching ? (
          <Loader />
        ) : (
          <CollectionTable
            headers={headers}
            data={data.items.map(item => { const row = buildRow(item); return { ...row, object: { ...row.object, active: item.activo } }; })}
            onToggle={permitted && !isError ? toggle : undefined}
            isBusy={toggleStatus.isLoading || isFetching}
            pageNumber={data.pageNumber}
            pageSize={data.pageSize}
          />
        )}
      </div>

      <div className="collection-nav">
        <button
          disabled={isFetching || isError || filtros.pageNumber <= 1}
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
          disabled={isFetching || isError || filtros.pageNumber >= Math.max(1, data.totalPages)}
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

export default Collection;
