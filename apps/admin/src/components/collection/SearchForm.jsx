import "./SearchForm.css";
import { faMagnifyingGlass } from "@fortawesome/free-solid-svg-icons";
import { useEffect, useRef, useState } from "react";
import FormControl from "../form/FormControl";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";

function SearchForm({
  options = [],
  handleAdd,
  handleBusqueda,
  usedOptions = [],
  title = "Inventarios",
}) {
  const searchRef = useRef(null);
  const [isSearch, setIsSearch] = useState(false);
  const [searchTerm, setSearchTerm] = useState("");
  const [availableOptions, setAvailableOptions] = useState([]);

  const handleSelect = (option) => {
    handleAdd(option);
    setSearchTerm("");
    setIsSearch(false);
  };

  const handleBuscar = () => {
    handleBusqueda(searchTerm);
  };

  useEffect(() => {
    const filtered = options.filter(
      (opt) => !usedOptions.some((used) => used.elementoID === opt.elementoID)
    );
    setAvailableOptions(filtered);
  }, [options, usedOptions]);

  useEffect(() => {
    const handleClickOutside = (event) => {
      if (searchRef.current && !searchRef.current.contains(event.target)) {
        setIsSearch(false);
      }
    };
    document.addEventListener("mousedown", handleClickOutside);

    return () => {
      document.removeEventListener("mousedown", handleClickOutside);
    };
  }, []);

  const handleKeyDown = (e) => {
    if (e.key === "Enter") {
      e.preventDefault();
      handleBuscar();
    }
  };

  return (
    <div className="form-table-search">
      <span style={{ fontWeight: "bolder", fontSize: "18px" }}>{title}</span>
      <div className="search-control" ref={searchRef}>
        <div className={`search-container ${isSearch ? "active" : ""}`}>
          <FormControl
            type="text"
            label="Buscar y agregar nuevo"
            placeholder="Buscar..."
            value={searchTerm}
            onFocus={() => setIsSearch(true)}
            onChange={(e) => setSearchTerm(e.target.value)}
            onKeyDown={handleKeyDown}
          />
          <div className="search-container-search">
            <div className="autocom-box">
              {isSearch &&
                availableOptions.map((option, index) => (
                  <li key={index} onClick={() => handleSelect(option)}>
                    {option.nombre}
                  </li>
                ))}
            </div>
          </div>
        </div>
        <button type="button" onClick={handleBuscar}>
          <FontAwesomeIcon icon={faMagnifyingGlass} />
        </button>
      </div>
    </div>
  );
}

export default SearchForm;
