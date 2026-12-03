import { useState } from "react";
import { useGetClientesQuery } from "../../api/clientesApi";
import {
  initialFilter,
  buildRow,
  filtroRapido,
  headers,
  ordenarPor,
} from "../../utils/clienteUtil";
import Collection from "../../components/collection/Collection";

function ClienteCollection() {
  const [filtros, setFiltros] = useState(initialFilter);

  return (
    <Collection
      title="Clientes"
      filtros={filtros}
      setFiltros={setFiltros}
      initialFilter={initialFilter}
      fetchQuery={useGetClientesQuery}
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

export default ClienteCollection;
