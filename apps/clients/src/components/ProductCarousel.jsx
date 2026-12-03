"use client";
import { Swiper, SwiperSlide } from "swiper/react";
import { Navigation } from "swiper/modules";
import "swiper/css";
import "swiper/css/navigation";
import "./ProductCarousel.css";
import { useNavigate } from "react-router-dom";

export default function ProductCarousel({ productos = [] }) {
  const navigate = useNavigate();

  const handleClick = (id) => {
    navigate(`/collections/view/${id}`);
  };

  return (
    <div className="carousel-container">
      <h2 className="carousel-title">Más productos</h2>

      <Swiper
        modules={[Navigation]}
        navigation
        loop
        spaceBetween={24}
        breakpoints={{
          320: { slidesPerView: 1 },
          640: { slidesPerView: 2 },
          1024: { slidesPerView: 3 },
        }}
        className="carousel-swiper"
      >
        {productos.map((p) => (
          <SwiperSlide key={p.productoID}>
            <div className="product-card">
              <div className="product-image-wrapper">
                <img
                  src={p.imagenUrl}
                  alt={p.nombre}
                  className="product-image"
                />
              </div>
              <p className="product-name">{p.nombre}</p>
              {p.precio && (
                <p className="product-price">Q{p.precio.toFixed(2)}</p>
              )}
              <button
                className="product-button"
                onClick={() => handleClick(p.productoID)}
              >
                Ver detalles
              </button>
            </div>
          </SwiperSlide>
        ))}
      </Swiper>
    </div>
  );
}
