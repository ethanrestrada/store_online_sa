import { Link } from "react-router-dom";
import "./HeaderNav.css";
import { useEffect, useState } from "react";

function HeaderNav({ categories = [], height, headerHeight }) {
  const [sizeX, setSizeX] = useState(0);

  useEffect(() => {
    const windowSize = () => {
      setSizeX(window.innerWidth);
    };

    windowSize();
    window.addEventListener("resize", windowSize);

    return () => {
      window.removeEventListener("resize", windowSize);
    };
  }, []);

  return (
    <nav
      style={{
        height: `${height + 2}px`,
        position: "fixed",
        top: `${headerHeight - 2}px`,
      }}
    >
      <ul>
        <li>
          <Link to="/collections/laptops">Laptops</Link>
        </li>
        <li>
          <Link to="/collections/celulares">Celulares</Link>
        </li>
        {/* <li>
          <Link to="/ubicaciones">Ubicaciones</Link>
        </li> */}
        <li>
          <Link to="/marcas">Marcas</Link>
        </li>
        <li>
          <Link to="/cotizaciones">Cotizaciones</Link>
        </li>
        {sizeX < 920 && (
          <>
            <li>
              <span className="titulo-categorias">Categorías</span>
            </li>
            {categories
              .filter(
                (el) => el.nombre !== "Laptops" && el.nombre !== "Celulares"
              )
              .map((el) => (
                <li key={el.categoriaProductoID}>
                  <Link to={`/collections/${encodeURIComponent(el.nombre)}`}>{el.nombre}</Link>
                </li>
              ))}
          </>
        )}
      </ul>
    </nav>
  );
}

export default HeaderNav;
