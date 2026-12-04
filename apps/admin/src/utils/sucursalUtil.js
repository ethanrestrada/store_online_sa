export const headers = ["#", "Nombre", ""];
export const formTableHeader = ["#", "Producto", "Inventario"];

export const initialFilter = {
  pageNumber: 1,
  pageSize: 10,
  orderBy: "nombre asc",
  busqueda: null,
  filtro: "activo",
};

export const initialForm = {
  nombre: "",
  direccion: "",
  telefono: "",
  email: "",
  imagenUrl: "",
  imagePreview: null,
  detalles: [],
};

export function buildRow(sucursal) {
  return {
    object: {
      id: sucursal.sucursalID,
      nombre: sucursal.nombre,
      img: sucursal.imagenUrl?.startsWith("http") ? sucursal.imagenUrl : undefined,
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
  { label: "Nombre", iconName: "branch", name: "nombre" },
  { label: "Dirección", iconName: "location", name: "direccion" },
  {
    label: "Teléfono",
    iconName: "phone",
    name: "telefono",
    type: "tel",
  },
  {
    label: "Correo electrónico",
    iconName: "email",
    name: "email",
    type: "text",
  },
];

export const validateForm = (form) => {
  let errors = {};

  // Nombre
  if (!form.nombre.trim()) {
    errors.nombre = "El nombre es obligatorio";
  }

  // Dirección
  if (!form.direccion.trim()) {
    errors.direccion = "La dirección es obligatoria";
  }

  // Teléfono
  if (!form.telefono.trim()) {
    errors.telefono = "El número de teléfono es obligatorio";
  } else if (!/^\d{8,15}$/.test(form.telefono)) {
    errors.telefono =
      "El teléfono debe contener entre 8 y 15 dígitos numéricos";
  }

  // Email
  if (!form.email.trim()) {
    errors.email = "El correo electrónico es obligatorio";
  } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) {
    errors.email = "Debe ingresar un correo electrónico válido";
  }

  return errors;
};
