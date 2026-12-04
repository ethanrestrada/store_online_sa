import QueryError from "../../components/QueryError";
import { useState } from "react";
import { useGetProductosQuery } from "../../api/productosApi";
import { useGetMarcasProductoQuery } from "../../api/marcasApi";
import { useGetCategoriasQuery } from "../../api/categoriasApi";
import Collection from "../../components/collection/Collection";
import {
  initialFilter,
  buildRow,
  filtroRapido,
  headers,
  ordenarPor,
} from "../../utils/productUtil";

function ProductoCollection() {
  const [filtros, setFiltros] = useState(initialFilter);
  const categoriesQuery = useGetCategoriasQuery(undefined, { refetchOnMountOrArgChange: true });
  const categorias = categoriesQuery.currentData ?? [];
  const categoria = categorias.find(item => item.categoriaProductoID == filtros.categoria)?.nombre ?? "";
  const brandsQuery = useGetMarcasProductoQuery({ categorias: categoria ? [categoria] : null }, { refetchOnMountOrArgChange: true });
  const marcas = brandsQuery.currentData ?? [];

  return (
    <>
    {categoriesQuery.isError && <QueryError message="No se pudieron cargar las categorías." retry={categoriesQuery.refetch} />}
    {brandsQuery.isError && <QueryError message="No se pudieron cargar las marcas." retry={brandsQuery.refetch} />}
    <Collection
      title="Productos"
      filtros={filtros}
      setFiltros={setFiltros}
      initialFilter={initialFilter}
      fetchQuery={useGetProductosQuery}
      headers={headers}
      buildRow={buildRow}
      filtersConfig={[
        {
          label: "Categorías",
          key: "categoria",
          options: categorias.map((c) => ({
            order: c.categoriaProductoID,
            label: c.nombre,
          })),
        },
        {
          label: "Marcas",
          key: "marca",
          options: marcas.map((m) => ({ order: m.marcaID, label: m.nombre })),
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
    </>
  );
}

export default ProductoCollection;
