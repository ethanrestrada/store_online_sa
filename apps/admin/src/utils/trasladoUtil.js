export const headers = [
  "#",
  "Sucursal Origen",
  "Sucursal Destino",
  "Fecha",
  "Estado",
  "",
];
export const formTableHeader = ["#", "Producto", "Cantidad"];

const user = JSON.parse(localStorage.getItem("user"));
const sucursalID = user?.sucursal.sucursalID;

export const initialForm = {
  fechaSolicitud: new Date().toISOString().split("T")[0],
  sucursalDestinoID: 0,
  sucursalOrigenID: sucursalID,
  estado: "PENDIENTE",
  usuarioID: 0,
  serie: "",
  detalles: [],
  fechaEnvio: null,
};

export const initialFilter = {
  pageNumber: 1,
  pageSize: 10,
  orderBy: "nombre asc",
  busqueda: null,
  filtro: "activo",
  sucursalID,
};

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

export const getSelectEstado = (
  estado = "SOLICITADO",
  isEditPage,
  esSolicitante = true
) => {
  const opcionesSolicitante = [
    { order: "SOLICITADO", label: "Solicitado" },
    { order: "RECIBIDO", label: "Recibido" },
  ];

  const opcionesEnviador = [{ order: "ENVIADO", label: "Enviado" }];

  const opciones = esSolicitante ? opcionesSolicitante : opcionesEnviador;

  const opcionesDisponibles = isEditPage
    ? opciones
    : opciones.filter((o) => o.order === estado);

  return [
    {
      label: "Estado",
      name: "estado",
      options: opcionesDisponibles,
      initialValue:
        estado && opciones.find((opt) => opt.order === estado)
          ? opciones.find((opt) => opt.order === estado)
          : opciones[0],
    },
  ];
};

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
  {
    label: "Solicitados por mí",
    order: "solicitados",
  },
  {
    label: "Solicitados a mí",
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

export const validateForm = (form) => {
  let errors = {};

  if (form.sucursalDestinoID <= 0) {
    errors.sucursalDestinoID = "Debe seleccionar una sucursal de destino*";
  }

  // if (!form.fecha) {
  //   errors.fecha = "Debe ingresar una fecha de inicio";
  // }

  return errors;
};
