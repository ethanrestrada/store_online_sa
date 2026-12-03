import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import {
  faUser,
  faLock,
  faMagnifyingGlass,
  faTag,
  faDollarSign,
  faAlignLeft,
  faBarcode,
  faTrademark,
  faBoxes,
  faBuilding,
  faMapMarkerAlt,
  faPhone,
  faEnvelope,
  faCircleUser,
  faCalendarDays,
  faStore,
  faFileInvoice,
} from "@fortawesome/free-solid-svg-icons";
import "./FormControl.css";

function FormControl({
  label,
  iconName,
  type = "text",
  name,
  placeholder = "",
  value,
  onChange,
  errorMessage,
  ...rest
}) {
  const icons = {
    user: faUser,
    lock: faLock,
    search: faMagnifyingGlass,
    product: faTag,
    price: faDollarSign,
    description: faAlignLeft,
    sku: faBarcode,
    brand: faTrademark,
    category: faBoxes,
    branch: faBuilding,
    location: faMapMarkerAlt,
    phone: faPhone,
    email: faEnvelope,
    username: faCircleUser,
    date: faCalendarDays,
    sucursal: faStore,
    serie: faFileInvoice,
  };

  return (
    <div className="form-control">
      {label && <label htmlFor={name}>{label}</label>}
      <div
        className="input-control"
        style={{ border: errorMessage ? "1px solid red" : "1px solid #ccc" }}
      >
        {iconName && (
          <div
            className="input-icon"
            style={{
              borderRight: errorMessage ? "1px solid red" : "1px solid #ccc",
            }}
          >
            <FontAwesomeIcon icon={icons[iconName]} />
          </div>
        )}
        <input
          name={name}
          id={name}
          type={type}
          placeholder={placeholder}
          value={value}
          onChange={onChange}
          {...rest}
        />
      </div>
      {errorMessage && <span className="error-message">{errorMessage}*</span>}
    </div>
  );
}

export default FormControl;
