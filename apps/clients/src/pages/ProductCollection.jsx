import { useCallback, useEffect, useMemo } from "react";
import { useParams, useSearchParams } from "react-router-dom";
import { useGetProductosQuery } from "../api/productosApi";
import { useGetCategoriasProductoQuery } from "../api/categoriasApi";
import { useGetMarcasProductoQuery } from "../api/marcasApi";
import CollectionSideBar from "../components/collections/CollectionSideBar";
import ProductCard from "../components/collections/ProductCard";
import CollectionFilter from "../components/collections/CollectionFilter";
import { readCatalogFilters, catalogSearch, changeCatalogFilters } from "../utils/catalogFilters";
import "./ProductCollection.css";

function ProductCollection() {
  const { slug: categoria = null } = useParams();
  const [params, setParams] = useSearchParams();
  const filtros = useMemo(() => readCatalogFilters(params, categoria), [params, categoria]);
  const setFiltros = useCallback(change => {
    const next = changeCatalogFilters(filtros, change);
    setParams(catalogSearch(next), { replace: next.pageNumber === filtros.pageNumber });
  }, [filtros, setParams]);
  const query = useGetProductosQuery(filtros, { refetchOnMountOrArgChange: true });
  const categoriasQuery = useGetCategoriasProductoQuery({ busqueda: filtros.busqueda, categorias: categoria ? [categoria] : null });
  const marcasQuery = useGetMarcasProductoQuery({ precioMin: filtros.precioMin, precioMax: filtros.precioMax,
    busqueda: filtros.busqueda, categorias: filtros.categorias });
  const productos = query.currentData;
  const lastPage = Math.max(1, productos?.totalPages ?? 1);
  const outOfRange = Boolean(productos && !query.isError && filtros.pageNumber > lastPage);
  useEffect(() => {
    if (outOfRange && !query.isFetching) {
      setParams(catalogSearch({ ...filtros, pageNumber: lastPage }), { replace: true });
    }
  }, [outOfRange, query.isFetching, filtros, lastPage, setParams]);
  return <div className="product-collection">
    <div className="collection-filters-container"><CollectionFilter filtros={filtros} setFiltros={setFiltros} /></div>
    <div className="collection-content">
      <div className="collection-side-bar-container">
        {categoriasQuery.isError && <p role="alert">No se pudieron cargar las categorías. <button onClick={categoriasQuery.refetch}>Reintentar categorías</button></p>}
        {marcasQuery.isError && <p role="alert">No se pudieron cargar las marcas. <button onClick={marcasQuery.refetch}>Reintentar marcas</button></p>}
        {(categoriasQuery.isFetching || marcasQuery.isFetching) && <p role="status">Cargando filtros…</p>}
        <CollectionSideBar marcas={marcasQuery.isError ? [] : marcasQuery.currentData ?? []}
          categorias={categoriasQuery.isError ? [] : categoriasQuery.currentData ?? []}
          filtros={filtros} setFiltros={setFiltros} categoriaSlug={categoria} />
      </div>
      <section className="catalog-results" aria-label="Productos del catálogo" aria-busy={query.isFetching}>
        {query.isError ? <div role="alert"><p>No se pudieron cargar los productos.</p><button onClick={query.refetch}>Reintentar productos</button></div>
          : !productos || outOfRange ? <p role="status">Cargando productos…</p>
          : <>
            {query.isFetching && <p role="status">Actualizando productos…</p>}
            {productos.items.length === 0 ? <p role="status">No hay productos para estos filtros.</p>
              : <div className="products">{productos.items.map(producto => <ProductCard key={producto.productoID} producto={producto} />)}</div>}
            <nav className="catalog-pagination" aria-label="Páginas del catálogo">
              <button disabled={query.isFetching || filtros.pageNumber <= 1} onClick={() => setFiltros({ pageNumber: filtros.pageNumber - 1 })}>Anterior</button>
              <span>Página {filtros.pageNumber} de {lastPage} · {productos.totalCount} productos</span>
              <button disabled={query.isFetching || filtros.pageNumber >= lastPage} onClick={() => setFiltros({ pageNumber: filtros.pageNumber + 1 })}>Siguiente</button>
            </nav>
          </>}
      </section>
    </div>
  </div>;
}
export default ProductCollection;
