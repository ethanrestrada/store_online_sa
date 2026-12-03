export const headers = ["#", "Nombre", ""];

export const initialFilter = {
  pageNumber: 1,
  pageSize: 10,
  orderBy: "nombre asc",
  busqueda: null,
  filtro: "activo",
};

export const initialForm = {
  nombre: "",
  imagePreview: "",
  imagen: null,
};

export function buildRow(marca) {
  return {
    object: {
      id: marca.marcaID,
      nombre: marca.nombre,
      img: marca.imagenUrl,
    },
  };
}

export const filtroRapido = [
  {
    label: "Activos",
    order: "activo",
  },
  {
    label: "Inactivos",
    order: "inactivo",
  },
];

export const ordenarPor = [
  {
    label: "Alfabéticamente, A-Z",
    order: "nombre asc",
  },
  {
    label: "Alfabéticamente, Z-A",
    order: "nombre desc",
  },
];

export const fields = [
  { label: "Nombre", iconName: "product", name: "nombre", alone: true },
];

export const validateForm = (form) => {
  let errors = {};

  if (!form.nombre.trim()) {
    errors.nombre = "El nombre de la marca es obligatorio";
  }

  return errors;
};
