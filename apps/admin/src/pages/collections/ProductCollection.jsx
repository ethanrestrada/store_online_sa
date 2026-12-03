import { useEffect, useState } from "react";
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
  const [categoria, setCategoria] = useState("");

  const { data: categorias = [] } = useGetCategoriasQuery({
    refetchOnMountOrArgChange: true,
  });
  const { data: marcas = [] } = useGetMarcasProductoQuery(
    {
      categorias: categoria ? [categoria] : null,
    },
    { refetchOnMountOrArgChange: true }
  );

  useEffect(() => {
    if (filtros.categoria) {
      setCategoria(
        categorias.find((c) => c.categoriaProductoID == filtros.categoria)
          .nombre || ""
      );
    } else {
      setCategoria("");
    }
  }, [filtros.categoria, categorias, categoria]);

  return (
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
  );
}

export default ProductoCollection;
