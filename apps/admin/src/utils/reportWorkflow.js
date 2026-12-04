export const reportMonths = ["enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre"];
export function reportBranch(session, selected) { return session?.isAdministrator ? selected || null : session?.branchId; }
export function monthlyTotals(rows) {
  const totals = Array(12).fill(0);
  for (const row of rows) {
    const month = row.numeroMes ?? reportMonths.indexOf(row.mes?.toLowerCase()) + 1;
    if (month >= 1 && month <= 12) totals[month - 1] += Number(row.cantidadVendida);
  }
  return totals;
}
export function reportDateRange(now = new Date()) {
  const year = now.getFullYear();
  return { fechaDesde: `${year}-01-01`, fechaHasta: `${year}-${String(now.getMonth() + 1).padStart(2, "0")}-${String(now.getDate()).padStart(2, "0")}` };
}
export function validateReportRange(range) {
  const valid = value => /^\d{4}-\d{2}-\d{2}$/.test(value) && Number(value.slice(0, 4)) > 0 && Number.isFinite(Date.parse(value)) && new Date(value).toISOString().slice(0, 10) === value;
  if (!valid(range.fechaDesde) || !valid(range.fechaHasta)) return "Indique fechas válidas.";
  return range.fechaDesde > range.fechaHasta ? "La fecha inicial no puede superar la fecha final." : "";
}
