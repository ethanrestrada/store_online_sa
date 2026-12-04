import img from "../assets/user.svg";

export const headers = ["#", "Nombre", ""];

export const initialFilter = {
  pageNumber: 1,
  pageSize: 10,
  orderBy: "nombre asc",
  busqueda: null,
  categoria: null,
  marca: null,
  filtro: "activo",
};

export const initialForm = {
  nombre: "",
  email: "",
  telefono: "",
  direccion: "",
  contrasena: "",
  nombreUsuario: "",
};

export function buildRow(cliente) {
  return {
    object: {
      id: cliente.clienteID,
      nombre: cliente.nombre,
      img,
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
  {
    label: "Fecha, antiguo(a) a reciente",
    order: "recientes asc",
  },
  {
    label: "Fecha, reciente a antiguo(a)",
    order: "recientes desc",
  },
];

export const fields = [
  { label: "Nombre", iconName: "user", name: "nombre" },
  { label: "Nombre de usuario", iconName: "username", name: "nombreUsuario" },

  {
    label: "Correo electrónico",
    iconName: "email",
    name: "email",
    type: "text",
  },
  { label: "Teléfono", iconName: "phone", name: "telefono", type: "tel" },
  { label: "Dirección", iconName: "location", name: "direccion" },
  {
    label: "Contraseña",
    iconName: "lock",
    name: "contrasena",
    type: "password",
  },
];

export const validateForm = (form) => {
  let errors = {};

  // Nombre
  if (!form.nombre.trim()) {
    errors.nombre = "El nombre es obligatorio";
  }

  // Email
  if (!form.email.trim()) {
    errors.email = "El correo electrónico es obligatorio";
  } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) {
    errors.email = "Debe ingresar un correo electrónico válido";
  }

  // Teléfono
  if (!form.telefono.trim()) {
    errors.telefono = "El teléfono es obligatorio";
  } else if (!/^\d{8,15}$/.test(form.telefono)) {
    errors.telefono = "El teléfono debe tener entre 8 y 15 dígitos numéricos";
  }

  // Dirección
  if (!form.direccion.trim()) {
    errors.direccion = "La dirección es obligatoria";
  }

  // Nombre de usuario
  if (!form.nombreUsuario.trim()) {
    errors.nombreUsuario = "El nombre de usuario es obligatorio";
  }

  return errors;
};
