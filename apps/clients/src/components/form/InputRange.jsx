import React, { useState, useEffect, useRef } from "react";
import "./InputRange.css";

function InputRange({ minValue = 0, maxValue = 10000, onChange }) {
  const [minPrice, setMinPrice] = useState(minValue);
  const [maxPrice, setMaxPrice] = useState(maxValue);
  const priceGap = 1000;
  const maxRange = 10000;
  const rangeRef = useRef(null);

  const handlePriceInputChange = (e, type) => {
    const value = parseInt(e.target.value) || 0;
    if (type === "min") {
      if (maxPrice - value >= priceGap) setMinPrice(value);
    } else {
      if (value - minPrice >= priceGap && value <= maxRange) setMaxPrice(value);
    }
  };

  useEffect(() => {
    if (rangeRef.current) {
      const leftPercent = (minPrice / maxRange) * 100;
      const rightPercent = 100 - (maxPrice / maxRange) * 100;
      rangeRef.current.style.left = `${leftPercent}%`;
      rangeRef.current.style.right = `${rightPercent}%`;
    }

    if (onChange) onChange(minPrice, maxPrice);
  }, [minPrice, maxPrice]);

  const handleRangeChange = (e, type) => {
    const value = parseInt(e.target.value);
    if (type === "min") {
      if (maxPrice - value < priceGap) setMinPrice(maxPrice - priceGap);
      else setMinPrice(value);
    } else {
      if (value - minPrice < priceGap) setMaxPrice(minPrice + priceGap);
      else setMaxPrice(value);
    }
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
        <div className="progress" ref={rangeRef}></div>
      </div>
      <div className="range-input">
        <input
          type="range"
          className="range-min"
          min="0"
          max={maxRange}
          value={minPrice}
          step="100"
          onChange={(e) => handleRangeChange(e, "min")}
        />
        <input
          type="range"
          className="range-max"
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
            onChange={(e) => handlePriceInputChange(e, "min")}
            readOnly
          />
          <input
            type="number"
            value={maxPrice}
            onChange={(e) => handlePriceInputChange(e, "max")}
            readOnly
          />
        </div>
      </div>
    </div>
  );
}

export default InputRange;
