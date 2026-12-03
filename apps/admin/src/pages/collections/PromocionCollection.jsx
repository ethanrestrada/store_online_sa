import { useState } from "react";
import { useGetPromocionesQuery } from "../../api/promocionesApi";
import Collection from "../../components/collection/Collection";
import {
  initialFilter,
  buildRow,
  filtroRapido,
  headers,
  ordenarPor,
} from "../../utils/promocionUtil";

function PromocionCollection() {
  const [filtros, setFiltros] = useState(initialFilter);

  return (
    <Collection
      title="Promociones"
      filtros={filtros}
      setFiltros={setFiltros}
      initialFilter={initialFilter}
      fetchQuery={useGetPromocionesQuery}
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

export default PromocionCollection;
