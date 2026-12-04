import { getEmployeeSession } from "@store/auth";
import { useGetSucursalBusquedaQuery } from "../../api/sucursalesApi";
import QueryError from "../QueryError";
import { useGetPerfilQuery } from "../../api/usuariosApi";

export function ReportBranchFilter({ value, onChange }) {
  const session = getEmployeeSession();
  const query = useGetSucursalBusquedaQuery({}, { skip: !session?.isAdministrator, refetchOnMountOrArgChange: true });
  const profile = useGetPerfilQuery(undefined, { skip: !session || session.isAdministrator, refetchOnMountOrArgChange: true });
  if (!session) return <p>Sesión no disponible</p>;
  if (!session.isAdministrator) return <div>
    <p>Sucursal: {profile.isError ? "No disponible" : profile.currentData?.sucursal?.nombre || (profile.isFetching || profile.isLoading ? "Cargando…" : "No disponible")}</p>
    {profile.isError && <QueryError message="No se pudo consultar el nombre de la sucursal." retry={profile.refetch} />}
  </div>;
  return <div>
    <label>Sucursal <select value={value ?? ""} onChange={event => onChange(event.target.value ? Number(event.target.value) : null)} disabled={query.isFetching}>
      <option value="">Todas las sucursales</option>
      {(query.currentData ?? []).map(branch => <option key={branch.sucursalID} value={branch.sucursalID}>{branch.nombre}</option>)}
    </select></label>
    {query.isFetching && <p role="status">Cargando sucursales…</p>}
    {query.isError && <QueryError message="No se pudieron consultar las sucursales." retry={query.refetch} />}
  </div>;
}
export function ReportResult({ query, empty, children }) {
  if (query.isError) return <QueryError message="No se pudo consultar el reporte." retry={query.refetch} />;
  if (query.isFetching || !query.currentData) return <p role="status">Cargando reporte…</p>;
  if (empty) return <p role="status">No hay datos para estos filtros.</p>;
  return children;
}
export function ReportPagination({ page, result, disabled, onChange }) {
  const last = Math.max(1, result?.totalPages ?? 1);
  return <nav aria-label="Páginas del reporte">
    <button disabled={disabled || page <= 1} onClick={() => onChange(page - 1)}>Anterior</button>
    <span> Página {page} de {last} · {result?.totalCount ?? 0} registros </span>
    <button disabled={disabled || page >= last} onClick={() => onChange(page + 1)}>Siguiente</button>
  </nav>;
}
