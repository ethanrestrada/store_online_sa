import { monthlyTotals, reportMonths } from "../../utils/reportWorkflow";
export default function MonthlyChart({ rows, year }) {
  const totals = monthlyTotals(rows);
  const maximum = Math.max(1, ...totals);
  return <figure className="monthly-chart"><figcaption>Unidades vendidas por mes · {year}</figcaption>
    <div className="monthly-chart-scroll"><svg viewBox="0 0 800 280" role="img" aria-label={`Unidades vendidas por mes de ${year}`}>
      {[0, 0.5, 1].map(ratio => <g key={ratio} aria-hidden="true"><line x1="50" x2="780" y1={225 - ratio * 180} y2={225 - ratio * 180} stroke="#e8edf4" strokeDasharray="4 4" />
        <text x="40" y={230 - ratio * 180} textAnchor="end" fontSize="11" fill="#64748b">{Math.round(maximum * ratio).toLocaleString("es-GT")}</text></g>)}
      {totals.map((value, index) => {
        const height = value / maximum * 180;
        return <g key={index}><title>{`${reportMonths[index]}: ${value} unidades`}</title>
          <rect x={index * 60 + 65} y={225 - height} width="32" height={height} rx="5" fill={value === maximum ? "#0f766e" : "#2a5481"} />
          <text x={index * 60 + 81} y={214 - height} textAnchor="middle" fontSize="12" fill="#334155">{value}</text>
          <text x={index * 60 + 81} y="250" textAnchor="middle" fontSize="12" fill="#64748b">{reportMonths[index].slice(0, 3)}</text>
        </g>;
      })}
    </svg></div>
  </figure>;
}
