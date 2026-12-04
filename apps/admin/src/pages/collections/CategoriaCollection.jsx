import { useState } from "react";
import Collection from "../../components/collection/Collection";
import { useGetCategoriesAdminQuery } from "../../api/mantenimientoApi";
const initial = { filtro: "activo", pageNumber: 1, pageSize: 10, busqueda: "" };
export default function CategoriaCollection() {
  const [filtros, setFiltros] = useState(initial);
  return <Collection title="Categorías" filtros={filtros} setFiltros={setFiltros} initialFilter={initial}
    fetchQuery={useGetCategoriesAdminQuery} headers={["#", "Nombre", ""]}
    buildRow={item => ({ object: { id: item.categoriaID, nombre: item.nombre } })}
    filtersConfig={[{ key: "filtro", label: "Estado", options: [{ order: "activo", label: "Activas" }, { order: "inactivo", label: "Inactivas" }, { order: "todos", label: "Todas" }] }]} />;
}
