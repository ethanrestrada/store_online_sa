import {
  initialFilter,
  buildRow,
  filtroRapido,
  headers,
  ordenarPor,
} from "../../utils/sucursalUtil";
import Collection from "../../components/collection/Collection";
import { useState } from "react";
import { useGetSucursalesQuery } from "../../api/sucursalesApi";

function SucursalCollection() {
  const [filtros, setFiltros] = useState(initialFilter);

  return (
    <Collection
      title="Sucursales"
      filtros={filtros}
      setFiltros={setFiltros}
      initialFilter={initialFilter}
      fetchQuery={useGetSucursalesQuery}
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

export default SucursalCollection;
