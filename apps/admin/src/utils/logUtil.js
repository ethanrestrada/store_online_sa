const user = JSON.parse(localStorage.getItem("user"));
const sucursalID = user?.sucursal.sucursalID;

export const headers = [
  "#",
  "Acción",
  "Fecha",
  "Observaciones",
  "Realizado por",
];

export const initialFilter = {
  pageNumber: 1,
  pageSize: 10,
  orderBy: "nombre asc",
  filtro: "activo",
  sucursalID,
};

export const formatearFecha = (fechaIso) => {
  const fecha = new Date(fechaIso);
  const formateada = fecha.toLocaleString("es-GT", {
    dateStyle: "medium",
    timeStyle: "short",
  });

  return formateada;
};

export const filtroRapido = [
  {
    label: "Hoy",
    order: "hoy",
  },
  {
    label: "Últimos 7 días",
    order: "ultimos 7 dias",
  },
  {
    label: "Último mes",
    order: "ultimo mes",
  },
  {
    label: "Ventas",
    order: "venta",
  },
  {
    label: "Inicios de sesión",
    order: "inicio de sesion",
  },
  {
    label: "Backups",
    order: "backup",
  },
  {
    label: "Recientes",
    order: "recientes",
  },
];

export const ordenarPor = [
  {
    label: "Fecha, más antiguo(a) primero",
    order: "fecha asc",
  },
  {
    label: "Fecha, más reciente primero",
    order: "fecha desc",
  },
  {
    label: "Acción, A-Z",
    order: "accion asc",
  },
  {
    label: "Acción, Z-A",
    order: "accion desc",
  },
  {
    label: "Usuario, A-Z",
    order: "usuario asc",
  },
  {
    label: "Usuario, Z-A",
    order: "usuario desc",
  },
  {
    label: "Sucursal, menor a mayor",
    order: "sucursal asc",
  },
  {
    label: "Sucursal, mayor a menor",
    order: "sucursal desc",
  },
];
