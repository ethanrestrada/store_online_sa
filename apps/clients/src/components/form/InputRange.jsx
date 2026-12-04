import "./InputRange.css";

function InputRange({ minValue = 0, maxValue = 10000, onChange }) {
  const minPrice = minValue;
  const maxPrice = maxValue;
  const priceGap = 1000;
  const maxRange = 10000;
  const handleRangeChange = (event, type) => {
    const value = Number(event.target.value);
    if (type === "min") onChange(Math.max(0, Math.min(value, maxPrice - priceGap)), maxPrice);
    else onChange(minPrice, Math.min(maxRange, Math.max(value, minPrice + priceGap)));
  };

  const formatearPrecio = (precio) => {
    return Intl.NumberFormat("es-GT", {
      style: "currency",
      currency: "GTQ",
      minimumFractionDigits: 2,
    }).format(precio);
  };

  return (
    <div className="wrapper">
      <span className="range-title">Precio</span>
      <div className="space"></div>
      <div className="slider">
        <div className="progress" style={{ left: `${minPrice / maxRange * 100}%`, right: `${100 - maxPrice / maxRange * 100}%` }}></div>
      </div>
      <div className="range-input">
        <input
          type="range"
          className="range-min"
          aria-label="Precio mínimo"
          min="0"
          max={maxRange}
          value={minPrice}
          step="100"
          onChange={(e) => handleRangeChange(e, "min")}
        />
        <input
          type="range"
          className="range-max"
          aria-label="Precio máximo"
          min="0"
          max={maxRange}
          value={maxPrice}
          step="100"
          onChange={(e) => handleRangeChange(e, "max")}
        />
      </div>
      <div className="price-input">
        <div className="field">
          <span>
            Precio:{" "}
            <span>
              {formatearPrecio(minPrice)} - {formatearPrecio(maxPrice)}
            </span>
          </span>
          <input
            type="number"
            value={minPrice}

            readOnly
          />
          <input
            type="number"
            value={maxPrice}

            readOnly
          />
        </div>
      </div>
    </div>
  );
}

export default InputRange;
