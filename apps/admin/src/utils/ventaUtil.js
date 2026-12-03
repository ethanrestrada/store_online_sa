const user = JSON.parse(localStorage.getItem("user"));
const sucursalID = user?.sucursal.sucursalID;

import { formatearPrecio } from "./productUtil";

export const headers = ["#", "Serie", "Fecha", "Estado", "Total", ""];
export const formTableHeader = [
  "#",
  "Producto",
  "Cantidad",
  "Precio Unitario",
  "Precio Descuento",
  "Promo",
  "Subt. original",
  "Subt. final",
];

export const initialFilter = {
  pageNumber: 1,
  pageSize: 10,
  orderBy: "nombre asc",
  busqueda: null,
  filtro: "activo",
  sucursalID,
};

export const initialForm = {
  fecha: new Date().toISOString().split("T")[0],
  clienteID: 0,
  estado: "PENDIENTE",
  detalles: [],
};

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

export const fields = [
  {
    label: "Fecha",
    name: "fecha",
    type: "date",
    iconName: "date",
    alone: true,
  },
];

export const getSelectFields = (estado = "PENDIENTE", isEditPage) => [
  {
    label: "Estado",
    name: "estado",
    options:
      estado === "PAGADO"
        ? [{ order: "PAGADO", label: "Pagado" }]
        : isEditPage
        ? [
            { order: "PENDIENTE", label: "Pendiente" },
            { order: "PAGADO", label: "Pagado" },
            { order: "CANCELADO", label: "Cancelado" },
          ]
        : [{ order: "PENDIENTE", label: "Pendiente" }],
    initialValue:
      estado === "PAGADO"
        ? { order: "PAGADO", label: "Pagado" }
        : (isEditPage
            ? [
                { order: "PENDIENTE", label: "Pendiente" },
                { order: "PAGADO", label: "Pagado" },
                { order: "CANCELADO", label: "Cancelado" },
              ]
            : [{ order: "PENDIENTE", label: "Pendiente" }]
          ).find((opt) => opt.order === estado) || null,
  },
];

export const validateForm = (form) => {
  let errors = {};

  if (form.clienteID <= 0) {
    errors.clienteID = "Debe seleccionar un cliente";
  }

  if (!form.fecha) {
    errors.fecha = "Debe ingresar una fecha de inicio";
  }

  return errors;
};
