import {
  getInitialFilter,
  headers,
  buildRow,
  filtroRapido,
  ordenarPor,
} from "../../utils/ventaUtil";
import { useState } from "react";
import Collection from "../../components/collection/Collection";
import { useGetVentasQuery } from "../../api/ventasApi";

function VentaCollection() {
  const [filtros, setFiltros] = useState(getInitialFilter);

  return (
    <Collection
      title="Ventas"
      filtros={filtros}
      setFiltros={setFiltros}
      initialFilter={getInitialFilter()}
      fetchQuery={useGetVentasQuery}
      headers={headers}
      buildRow={buildRow}
      filtersConfig={[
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
      ]}
    />
  );
}

export default VentaCollection;
