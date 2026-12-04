export function documentListQuery(path, { pageNumber = 1, pageSize = 10, estado = "", busqueda = "", fechaDesde = "", fechaHasta = "", sucursalId } = {}) {
  const params = new URLSearchParams({ pageNumber, pageSize });
  for (const [key, value] of Object.entries({ estado, busqueda: busqueda.trim(), fechaDesde, fechaHasta, sucursalId })) {
    if (value !== undefined && value !== null && value !== "") params.set(key, String(value));
  }
  return `${path}?${params}`;
}
