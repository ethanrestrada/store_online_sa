export default function RankingChart({ items, title, unit = "unidades", tone = "blue", maximum }) {
  const scale = Math.max(1, maximum ?? 0, ...items.map(item => item.value));
  return <figure className={`ranking-chart ranking-chart--${tone}`}>
    <figcaption>{title}</figcaption>
    <ol>
      {items.map((item, index) => <li key={item.id}>
        <div className="ranking-chart-label"><span className="ranking-chart-position">{index + 1}</span>
          <span title={item.label}>{item.label}{item.detail && <small>{item.detail}</small>}</span>
          <strong>{item.value.toLocaleString("es-GT")} <small>{unit}</small></strong>
        </div>
        <div className="ranking-chart-track" aria-hidden="true"><span style={{ width: `${Math.max(0, item.value) / scale * 100}%` }} /></div>
      </li>)}
    </ol>
  </figure>;
}
