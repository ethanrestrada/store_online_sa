import { useEffect, useState } from "react";
import { useParams, useSearchParams } from "react-router-dom";
import { useGetProductosQuery } from "../api/productosApi";
import { useGetCategoriasProductoQuery } from "../api/categoriasApi";
import { useGetMarcasProductoQuery } from "../api/marcasApi";
import CollectionSideBar from "../components/collections/CollectionSideBar";
import ProductCard from "../components/collections/ProductCard";
import CollectionFilter from "../components/collections/CollectionFilter";
import "./ProductCollection.css";

function ProductCollection() {
  const { slug: categoriaSlug } = useParams();
  const [searchParams] = useSearchParams();

  const busquedaQuery = searchParams.get("search");
  const categoria = categoriaSlug ?? null;
  const busqueda = busquedaQuery ?? null;

  const [filtros, setFiltros] = useState({
    precioMin: 0,
    precioMax: 10000,
    pageNumber: 1,
    pageSize: 10,
    orderBy: "nombre asc",
    busqueda,
    categorias: categoria ? [categoria] : null,
    marcas: null,
  });

  const filtroBusqueda = {
    busqueda,
    categorias: categoria ? [categoria] : null,
  };

  useEffect(() => {
    setFiltros((prev) => ({
      ...prev,
      busqueda,
      categorias: categoria ? [categoria] : null,
      pageNumber: 1,
    }));
  }, [categoria, busqueda]);

  useEffect(() => {
    setFiltros({
      precioMin: 0,
      precioMax: 10000,
      pageNumber: 1,
      pageSize: 10,
      orderBy: "nombre asc",
      busqueda: busqueda ?? null,
      categorias: categoria ? [categoria] : null,
      marcas: null,
    });
  }, [categoria, busqueda]);

  const { data: productos = {} } = useGetProductosQuery(filtros);
  const { data: categorias = [] } =
    useGetCategoriasProductoQuery(filtroBusqueda);
  const { data: marcas = [] } = useGetMarcasProductoQuery(filtros);

  return (
    <div className="product-collection">
      <div className="collection-filters-container">
        <CollectionFilter
          filtros={filtros}
          setFiltros={setFiltros}
          marcas={marcas}
          categorias={categorias}
        />
      </div>
      <div className="collection-content">
        <div className="collection-side-bar-container">
          <CollectionSideBar
            marcas={marcas}
            categorias={categorias}
            filtros={filtros}
            setFiltros={setFiltros}
            categoriaSlug={categoria}
          />
        </div>
        <div className="products">
          {Object.keys(productos).length > 0 &&
            productos.items.map((el) => (
              <ProductCard key={el.productoID} producto={el} />
            ))}
        </div>
      </div>
    </div>
  );
}

export default ProductCollection;
