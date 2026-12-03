import { useState } from "react";
import { useGetMarcasPaginadasQuery } from "../../api/marcasApi";
import {
  initialFilter,
  buildRow,
  headers,
  filtroRapido,
  ordenarPor,
} from "../../utils/marcaUtil";
import Collection from "../../components/collection/Collection";

function MarcaCollection() {
  const [filtros, setFiltros] = useState(initialFilter);

  return (
    <Collection
      title="Marcas"
      filtros={filtros}
      setFiltros={setFiltros}
      initialFilter={initialFilter}
      fetchQuery={useGetMarcasPaginadasQuery}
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

export default MarcaCollection;
