import { useEffect, useRef, useState } from "react";
import { faChevronDown } from "@fortawesome/free-solid-svg-icons";
import "./SelectMenu.css";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";

function SelectMenu({ onChange, options, value }) {
  const [isOpen, setIsOpen] = useState(false);
  const [selected, setSelected] = useState("Seleccione una opcion");
  const menuRef = useRef(null);

  const handleSelect = (option) => {
    setSelected(option.label);
    setIsOpen(false);
    onChange(option.order);
  };

  useEffect(() => {
    const handleClickOutside = (event) => {
      if (menuRef.current && !menuRef.current.contains(event.target)) {
        setIsOpen(false);
      }
    };

    document.addEventListener("mousedown", handleClickOutside);
    return () => document.removeEventListener("mousedown", handleClickOutside);
  }, []);

  return (
    <div ref={menuRef} className={`select-menu ${isOpen ? "active" : ""}`}>
      <div className="select-btn" onClick={() => setIsOpen(!isOpen)}>
        <span className="sBtn-text">{options.find(option => option.order === value)?.label || selected}</span>
        <FontAwesomeIcon
          icon={faChevronDown}
          className={`chevron-icon ${isOpen ? "rotate" : ""}`}
        />
      </div>

      {isOpen && (
        <ul className="options">
          {options.map((option, index) => (
            <li
              key={index}
              className="option"
              onClick={() => handleSelect(option)}
            >
              <span className="option-text">{option.label}</span>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}

export default SelectMenu;
