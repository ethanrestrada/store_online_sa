import { Link } from "react-router-dom";
import "./DropDownCategories.css";

function DropDownCategories({
  categories = [],
  setDisplayCategories,
  displayCategories,
  headerHeight,
}) {
  return (
    <ul
      className={`header-dropdown ${displayCategories && "is-visible"}`}
      style={{ top: `${headerHeight + 45}px` }}
    >
      {categories.map((el) => {
        return (
          <li key={el.categoriaProductoID}>
            <Link
              to={`/collections/${encodeURIComponent(el.nombre)}`}
              onClick={() => setDisplayCategories(false)}
            >
              {el.nombre}
            </Link>
          </li>
        );
      })}
    </ul>
  );
}

export default DropDownCategories;
