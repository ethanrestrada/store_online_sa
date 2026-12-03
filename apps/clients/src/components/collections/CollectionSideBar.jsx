import "./CollectionSideBar.css";

function CollectionSideBar({
  marcas = [],
  categorias = [],
  filtros,
  setFiltros,
  categoriaSlug,
}) {
  const handleMarcaChange = (event) => {
    const { name, checked } = event.target;

    setFiltros((prev) => {
      const marcasActuales = prev.marcas ?? [];

      return {
        ...prev,
        marcas: checked
          ? [...marcasActuales, name]
          : marcasActuales.filter((m) => m !== name),
      };
    });
  };

  const handleCategoriaChange = (event) => {
    const { name, checked } = event.target;

    setFiltros((prev) => {
      const categoriasActuales = prev.categorias ?? [];

      return {
        ...prev,
        categorias: checked
          ? [...categoriasActuales, name]
          : categoriasActuales.filter((c) => c !== name),
      };
    });
  };

  return (
    <aside className="collection-side-bar">
      <div className="side-marca">
        <h3>Marcas</h3>
        <ul>
          {marcas.map((el) => {
            return (
              <li key={el.marcaID} className="checkbox-container">
                <input
                  type="checkbox"
                  name={el.nombre}
                  id={`marca-${el.marcaID}`}
                  onChange={handleMarcaChange}
                  checked={filtros.marcas?.includes(el.nombre) ?? false}
                />
                <label htmlFor={`marca-${el.marcaID}`}>{el.nombre}</label>
              </li>
            );
          })}
        </ul>
      </div>
      <div className="side-categorias">
        <h3>Categorias</h3>
        <ul>
          {categorias.map((el) => {
            const esCategoriaSlug =
              categoriaSlug?.toLowerCase() === el.nombre.toLowerCase();

            return (
              <li key={el.categoriaID} className="checkbox-container">
                <input
                  type="checkbox"
                  name={el.nombre}
                  id={`cat-${el.categoriaID}`}
                  checked={
                    esCategoriaSlug
                      ? true
                      : filtros.categorias?.includes(el.nombre) ?? false
                  }
                  disabled={esCategoriaSlug}
                  onChange={handleCategoriaChange}
                />
                <label htmlFor={`cat-${el.categoriaID}`}>{el.nombre}</label>
              </li>
            );
          })}
        </ul>
      </div>
    </aside>
  );
}

export default CollectionSideBar;
