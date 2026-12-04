export const headers = [
  "#",
  "Traslado / origen",
  "Sucursal Destino",
  "Fecha",
  "Estado",
  "",
];
export const formTableHeader = ["#", "Producto", "Cantidad"];

import { getEmployeeSession } from "@store/auth";

export const getInitialForm = () => ({
  fechaSolicitud: new Date().toISOString().split("T")[0],
  sucursalDestinoID: 0,
  sucursalOrigenID: getEmployeeSession()?.branchId,
  estado: "SOLICITADO",
  usuarioID: 0,
  serie: "",
  detalles: [],
  fechaEnvio: null,
});

export const getInitialFilter = () => ({
  pageNumber: 1,
  pageSize: 10,
  orderBy: "nombre asc",
  busqueda: null,
  filtro: "todos",
  sucursalID: getEmployeeSession()?.branchId,
});

export function buildRow(traslado) {
  const fecha = new Date(traslado.fechaSolicitud);
  return {
    object: {
      id: traslado.trasladoID,
      nombre: traslado.serie,
      img: "https://placehold.co/200",
      subtitle: `Org. ${traslado.nombreSucursalOrigen}`,
    },
    destino: traslado.nombreSucursalDestino,
    fecha: fecha.toISOString().split("T")[0],
    estado: traslado.estado,
  };
}

export const filtroRapido = [
  // {
  //   label: "Todos",
  //   order: "todos",
  // },
  {
    label: "Pendientes",
    order: "pendiente",
  },
  {
    label: "Enviados",
    order: "enviado",
  },
  {
    label: "Recibidos",
    order: "recibido",
  },
  { label: "Anulados", order: "anulado" },
  {
    label: "Con origen en mi sucursal",
    order: "solicitados",
  },
  {
    label: "Con destino en mi sucursal",
    order: "recibidos",
  },
  {
    label: "Recientes (últimos 30 días)",
    order: "reciente",
  },
];

export const ordenarPor = [
  {
    label: "Fecha de solicitud, antiguo a reciente",
    order: "solicitud asc",
  },
  {
    label: "Fecha de solicitud, reciente a antiguo",
    order: "solicitud desc",
  },
  {
    label: "Sucursal origen, A-Z",
    order: "nombre asc",
  },
  {
    label: "Sucursal origen, Z-A",
    order: "nombre desc",
  },
];
