import { getEmployeeSession } from "@store/auth";

import { formatearPrecio } from "./productUtil";

export const headers = ["#", "Serie", "Fecha", "Estado", "Total", ""];
export const getInitialFilter = () => ({
  pageNumber: 1,
  pageSize: 10,
  orderBy: "nombre asc",
  busqueda: null,
  filtro: "todos",
  sucursalID: getEmployeeSession()?.branchId,
});

export function buildRow(venta) {
  const fecha = new Date(venta.fecha);
  return {
    object: {
      id: venta.ventaID,
      nombre: venta.serie,
      img: "https://nwsuezrjwffiuaftiwhj.supabase.co/storage/v1/object/public/iamges/defaults/venta_default.png",
      subtitle: `Cli. ${venta.nombreCliente}`,
    },
    fecha: fecha.toISOString().split("T")[0],
    estado: venta.estado,
    total: formatearPrecio(venta.total),
  };
}

export const filtroRapido = [
  {
    label: "Pendiente",
    order: "pendiente",
  },
  {
    label: "Pagado",
    order: "pagado",
  },
  {
    label: "Cancelado",
    order: "cancelado",
  },
];

export const ordenarPor = [
  {
    label: "Fecha, antiguo(a) a reciente",
    order: "fecha asc",
  },
  {
    label: "Fecha, reciente a antiguo(a)",
    order: "fecha desc",
  },
  {
    label: "Total, menor a mayor",
    order: "total asc",
  },
  {
    label: "Total, mayor a menor",
    order: "total desc",
  },
  {
    label: "Cliente, A-Z",
    order: "nombreCliente asc",
  },
  {
    label: "Cliente, Z-A",
    order: "nombreCliente desc",
  },
];
