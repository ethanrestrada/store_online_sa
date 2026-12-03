export { formatearPrecio } from "@store/utils";

export const limpiarString = (texto) => {
  if (texto.endsWith(".00%")) {
    return texto.substring(0, texto.length - 4) + "%";
  }
  return texto;
};
