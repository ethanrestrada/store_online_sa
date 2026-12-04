import {
  getInitialFilter,
  headers,
  buildRow,
  filtroRapido,
  ordenarPor,
} from "../../utils/trasladoUtil";
import { useState } from "react";
import Collection from "../../components/collection/Collection";
import { useGetTrasladosQuery } from "../../api/trasladosApi";

function TrasladoCollection() {
  const [filtros, setFiltros] = useState(getInitialFilter);

  return (
    <Collection
      title="Traslados"
      filtros={filtros}
      setFiltros={setFiltros}
      initialFilter={getInitialFilter()}
      fetchQuery={useGetTrasladosQuery}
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

export default TrasladoCollection;
