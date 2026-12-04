import { useState } from "react";
import { getEmployeeSession } from "@store/auth";
import { useGetSucursalBusquedaQuery } from "../api/sucursalesApi";
import { emptyDocumentFilters } from "../utils/documentFilters";
import "./DocumentFilters.css";

export default function DocumentFilters({ value, states, onApply }) {
  const [draft, setDraft] = useState(value);
  const [error, setError] = useState("");
  const administrator = getEmployeeSession()?.isAdministrator;
  const branches = useGetSucursalBusquedaQuery({}, { skip: !administrator, refetchOnMountOrArgChange: true });
  const change = event => setDraft(previous => ({ ...previous, [event.target.name]: event.target.value }));
  const submit = event => {
    event.preventDefault();
    if (draft.fechaDesde && draft.fechaHasta && draft.fechaDesde > draft.fechaHasta) {
      setError("La fecha inicial no puede ser posterior a la final."); return;
    }
    setError("");
    onApply({ ...draft, busqueda: draft.busqueda.trim(), sucursalId: administrator ? draft.sucursalId : "" });
  };
  return <form className="document-filters" aria-label="Buscar y filtrar documentos" onSubmit={submit}>
    <div className="document-filters-fields">
      <label className="admin-select-field document-filters-search">Buscar
        <input type="search" name="busqueda" value={draft.busqueda} maxLength={100} onChange={change} placeholder="Número o nombre del cliente" />
      </label>
      <label className="admin-select-field">Estado
        <select name="estado" value={draft.estado} onChange={change}>
          <option value="">Todos</option>{states.map(state => <option key={state}>{state}</option>)}
        </select>
      </label>
      <label className="admin-select-field">Desde
        <input type="date" name="fechaDesde" value={draft.fechaDesde} onChange={change} max={draft.fechaHasta || "9999-12-31"} />
      </label>
      <label className="admin-select-field">Hasta
        <input type="date" name="fechaHasta" value={draft.fechaHasta} onChange={change} min={draft.fechaDesde || undefined} max="9999-12-31" />
      </label>
      {administrator && <label className="admin-select-field">Sucursal
        <select name="sucursalId" value={draft.sucursalId} onChange={change} disabled={branches.isFetching || branches.isError}>
          <option value="">Todas las sucursales</option>
          {(branches.currentData ?? []).map(branch => <option key={branch.sucursalID} value={branch.sucursalID}>{branch.nombre}</option>)}
        </select>
      </label>}
      <button className="admin-btn" type="submit">Buscar</button>
      <button className="admin-btn admin-btn-secondary" type="button" onClick={() => {
        setDraft(emptyDocumentFilters); setError(""); onApply(emptyDocumentFilters);
      }}>Limpiar filtros</button>
    </div>
    {error && <p role="alert">{error}</p>}
    {administrator && branches.isError && <p role="alert">No se pudieron cargar las sucursales. <button type="button" onClick={branches.refetch}>Reintentar</button></p>}
  </form>;
}
