import { useState } from "react";
import { useGetUsuariosQuery } from "../../api/usuariosApi";
import Collection from "../../components/collection/Collection";
import {
  getInitialFilter,
  buildRow,
  filtroRapido,
  headers,
  ordenarPor,
  filtroRoles,
} from "../../utils/usuarioUtil";

function UsuarioCollection() {
  const [filtros, setFiltros] = useState(getInitialFilter);

  return (
    <Collection
      title="Usuarios"
      filtros={filtros}
      setFiltros={setFiltros}
      initialFilter={getInitialFilter()}
      fetchQuery={useGetUsuariosQuery}
      headers={headers}
      buildRow={buildRow}
      filtersConfig={[
        {
          label: "Roles",
          key: "filtro",
          options: filtroRoles,
        },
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

export default UsuarioCollection;
