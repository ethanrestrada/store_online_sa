export const formatearPrecio = (precio) => {
  return Intl.NumberFormat("es-GT", {
    style: "currency",
    currency: "GTQ",
    minimumFractionDigits: 2,
  }).format(precio);
};
