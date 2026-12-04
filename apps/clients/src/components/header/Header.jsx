import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faMagnifyingGlass,
  faCartShopping,
  faBorderAll,
  faBars,
} from "@fortawesome/free-solid-svg-icons";
import { faUser } from "@fortawesome/free-regular-svg-icons";
import { Link } from "react-router-dom";
import { forwardRef, useEffect, useState } from "react";
import HeaderNav from "./HeaderNav";
import { useGetCategoriasQuery } from "../../api/categoriasApi";
import DropDownCategories from "./DropDownCategories";
import { useNavigate } from "react-router-dom";
import "./Header.css";
import { getCustomerId } from "@store/auth";

const Header = forwardRef((props, ref) => {
  const [displayCategories, setDisplayCategories] = useState(false);
  const { currentData: categorias = [], isFetching: categoriesLoading, isError: categoriesError, refetch: retryCategories } = useGetCategoriasQuery();
  const navigate = useNavigate();

  const [searchTerm, setSearchTerm] = useState("");
  const [isNavVisible, setIsNavVisible] = useState(false);
  const [isMobile, setIsMobile] = useState(window.innerWidth < 920);

  const handleSearch = (e) => {
    e.preventDefault();
    if (searchTerm.trim() !== "") {
      navigate(`/collections?search=${encodeURIComponent(searchTerm.trim())}`);
    }
  };

  const handleClickCuenta = () => {
    if (getCustomerId()) {
      navigate("/account-info");
    } else {
      navigate("/login");
    }
  };

  useEffect(() => {
    const handleResize = () => {
      setIsMobile(window.innerWidth < 920);
      if (window.innerWidth >= 920) {
        setIsNavVisible(false);
      }
    };

    window.addEventListener("resize", handleResize);
    return () => window.removeEventListener("resize", handleResize);
  }, []);

  return (
    <header ref={ref}>
      <div className="header-main">
        <div className="header-logo">
          <FontAwesomeIcon
            icon={faBars}
            className="bars-icon"
            onClick={() => {
              if (isMobile) setIsNavVisible((prev) => !prev);
            }}
          />
          <img src="/public/logo.png" alt="Logo" />
        </div>
        <div className="header-categories">
          <button
            type="button"
            onClick={() => setDisplayCategories((prev) => !prev)}
          >
            <FontAwesomeIcon icon={faBorderAll} color="#383838" />
            <span>Categorias</span>
          </button>
        </div>
        <div className="header-search">
          <div className="search-input-container">
            <input
              type="text"
              name="header-search"
              id="header-search"
              placeholder="Búsqueda"
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
            />
            <FontAwesomeIcon
              icon={faMagnifyingGlass}
              className="loop-icon"
              onClick={handleSearch}
            />
          </div>
        </div>
        <div className="header-user">
          <div className="user-account">
            <button className="btn-mi-cuenta" onClick={handleClickCuenta}>
              <FontAwesomeIcon icon={faUser} className="user-icon" />
              <span>Mi cuenta</span>
            </button>
          </div>
          <div className="user-cart">
            <button type="button" onClick={() => navigate("/shopping-cart")}>
              <FontAwesomeIcon icon={faCartShopping} className="cart-icon" />
            </button>
          </div>
        </div>
      </div>
      {categoriesError && <p role="alert">No se pudieron cargar las categorías. <button onClick={retryCategories}>Reintentar categorías</button></p>}
      {categoriesLoading && <p role="status">Cargando categorías…</p>}
      <div className="header-nav" style={{}}>
        {(!isMobile || isNavVisible) && (
          <HeaderNav
            categories={categorias}
            height={isMobile ? window.innerHeight - props.headerHeight : 45}
            // overflow={isMobile && !isNavVisible ? "auto" : "visible"}
            headerHeight={props.headerHeight}
          />
        )}
      </div>
      <DropDownCategories
        categories={categorias}
        setDisplayCategories={setDisplayCategories}
        displayCategories={displayCategories}
        headerHeight={props.headerHeight}
      />
    </header>
  );
});

export default Header;
