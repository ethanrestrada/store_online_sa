const user = JSON.parse(localStorage.getItem("user"));
const sucursalID = user?.sucursal.sucursalID;

export const headers = ["#", "Nombre", ""];

export const initialFilter = {
  pageNumber: 1,
  pageSize: 10,
  orderBy: "nombre asc",
  busqueda: null,
  filtro: "activo",
  sucursalID,
};

export const initialForm = {
  nombre: "",
  nombreUsuario: "",
  email: "",
  imagen: null,
  imagenUrl: "",
  rolID: 0,
  contrasena: "",
};

export function buildRow(usuario) {
  return {
    object: {
      id: usuario.usuarioID,
      nombre: usuario.nombre,
      img: usuario.imagenUrl,
      subtitle: `Rol. ${usuario.nombreRol}`,
    },
  };
}

export const filtroRoles = [
  {
    label: "Gerente",
    order: "gerente",
  },
  {
    label: "Administrador",
    order: "administrador",
  },
];

export const filtroRapido = [
  {
    label: "Activos",
    order: "activo",
  },
  {
    label: "Inactivos",
    order: "inactivo",
  },
  {
    label: "Administrador",
    order: "administrador",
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
    label: "Rol, A-Z",
    order: "rol asc",
  },
  {
    label: "Rol, Z-A",
    order: "rol desc",
  },
  {
    label: "Fecha de creación, antiguo(a) a reciente",
    order: "creacion asc",
  },
  {
    label: "Fecha de creación, reciente a antiguo(a)",
    order: "creacion desc",
  },
];

export const fields = [
  { label: "Nombre completo", iconName: "user", name: "nombre" },
  { label: "Nombre de usuario", iconName: "username", name: "nombreUsuario" },
  {
    label: "Correo electrónico",
    iconName: "email",
    name: "email",
    type: "email",
  },
  {
    label: "Contraseña",
    iconName: "lock",
    name: "contrasena",
    type: "text",
  },
];

export const getSelectFields = (rol) => [
  {
    label: "Rol de usuario",
    name: "rolID",
    options: [
      {
        order: "1",
        label: "Administrador",
      },
      {
        order: "2",
        label: "Gerente",
      },
    ],
    initialValue: rol
      ? [
          { order: "1", label: "Administrador" },
          { order: "2", label: "Gerente" },
        ].find((opt) => opt.order === String(rol))
      : null,
  },
];

export const validateForm = (form) => {
  let errors = {};

  // Nombre completo
  if (!form.nombre.trim()) {
    errors.nombre = "El nombre completo es obligatorio";
  }

  // Nombre de usuario
  if (!form.nombreUsuario.trim()) {
    errors.nombreUsuario = "El nombre de usuario es obligatorio";
  }

  // Email
  if (!form.email.trim()) {
    errors.email = "El correo electrónico es obligatorio";
  } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) {
    errors.email = "Debe ingresar un correo electrónico válido";
  }

  // Rol
  if (!form.rolID || form.rolID === 0) {
    errors.rolID = "Debe seleccionar un rol";
  }

  return errors;
};
