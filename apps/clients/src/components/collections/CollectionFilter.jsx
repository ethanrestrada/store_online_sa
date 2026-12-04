import InputRange from "../form/InputRange";
import SelectMenu from "../form/SelectMenu";
import "./CollectionFilter.css";

const options = [
  {
    label: "Alfabéticamente, A-Z",
    order: "nombre asc",
  },
  {
    label: "Alfabéticamente, Z-A",
    order: "nombre desc",
  },
  {
    label: "Precio, menor a mayor",
    order: "precio asc",
  },
  {
    label: "Precio, mayor a menor",
    order: "precio desc",
  },
  {
    label: "Fecha, antiguo(a) a reciente",
    order: "recientes asc",
  },
  {
    label: "Fecha, reciente a antiguo(a)",
    order: "recientes desc",
  },
];

function FilterTag({ name, handleClick }) {
  return (
    <button className="filter-tag" id={name} onClick={handleClick}>
      {name} <span>x</span>
    </button>
  );
}

function CollectionFilter({ filtros, setFiltros }) {
  const handleRemoveMarca = (event) => {
    const { id } = event.currentTarget;

    setFiltros((prev) => {
      const marcasActuales = prev.marcas ?? [];

      return {
        ...prev,
        marcas: marcasActuales.filter((m) => m !== id),
      };
    });
  };

  return (
    <div className="collection-filters">
      <div className="price-filter">
        <InputRange
          minValue={filtros.precioMin}
          maxValue={filtros.precioMax}
          onChange={(nuevoMin, nuevoMax) => {
            setFiltros((prev) => ({
              ...prev,
              precioMin: nuevoMin,
              precioMax: nuevoMax,
            }));
          }}
        />
      </div>
      <div className="active-filters">
        {filtros.marcas?.map((el, index) => (
          <FilterTag key={index} name={el} handleClick={handleRemoveMarca} />
        ))}
      </div>
      <div className="quick-filter">
        <SelectMenu
          onChange={(orden) => {
            setFiltros((prev) => ({
              ...prev,
              orderBy: orden,
            }));
          }}
          options={options}
          value={filtros.orderBy}
        />
      </div>
    </div>
  );
}

export default CollectionFilter;
