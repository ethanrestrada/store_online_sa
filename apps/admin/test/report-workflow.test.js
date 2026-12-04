import assert from "node:assert/strict";
import { test } from "node:test";
import { monthlyTotals, reportBranch, reportDateRange, validateReportRange } from "../src/utils/reportWorkflow.js";
test("report scope keeps administrators global and managers in their token branch", () => {
  assert.equal(reportBranch({ isAdministrator: true, branchId: 1 }, null), null);
  assert.equal(reportBranch({ isAdministrator: true, branchId: 1 }, 3), 3);
  assert.equal(reportBranch({ isAdministrator: false, branchId: 2 }, 3), 2);
});
test("monthly chart sums products into twelve calendar months and preserves zero months", () => {
  assert.deepEqual(monthlyTotals([{ numeroMes: 2, cantidadVendida: 4 }, { numeroMes: 2, cantidadVendida: 6 }, { numeroMes: 12, cantidadVendida: 1 }]), [0, 10, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1]);
});
test("date filters reject missing, invalid and reversed dates before requesting a report", () => {
  assert.equal(validateReportRange({ fechaDesde: "2024-02-29", fechaHasta: "2024-02-29" }), "");
  for (const range of [{ fechaDesde: "2026-02-30", fechaHasta: "2026-03-01" }, { fechaDesde: "", fechaHasta: "2026-01-01" }, { fechaDesde: "2026-03-01", fechaHasta: "2026-02-01" }]) assert.notEqual(validateReportRange(range), "");
  assert.deepEqual(reportDateRange(new Date(2026, 11, 4)), { fechaDesde: "2026-01-01", fechaHasta: "2026-12-04" });
});
