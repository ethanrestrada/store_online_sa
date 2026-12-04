export const headers = ["#", "Nombre", "Tipo de descuento", "Valor", ""];
export const formTableHeader = ["#", "Producto"];

export const initialFilter = {
  pageNumber: 1,
  pageSize: 10,
  orderBy: "nombre asc",
  busqueda: null,
  filtro: "activo",
};

export const initialForm = {
  nombre: "",
  tipoDescuento: "",
  valorDescuento: 0,
  fechaInicio: new Date().toISOString().split("T")[0],
  fechaFin: new Date(new Date().setDate(new Date().getDate() + 7))
    .toISOString()
    .split("T")[0],
  detalles: [],
};

export const formatearPrecio = (precio) => {
  return Intl.NumberFormat("es-GT", {
    style: "currency",
    currency: "GTQ",
    minimumFractionDigits: 2,
  }).format(precio);
};

export function buildRow(promocion) {
  return {
    object: {
      id: promocion.promocionID,
      nombre: promocion.nombre,
      img: "https://nwsuezrjwffiuaftiwhj.supabase.co/storage/v1/object/public/iamges/defaults/promocion_default.jpg",
    },
    tipoDescuento: promocion.tipoDescuento,
    valorDescuento:
      promocion.tipoDescuento === "PORCENTAJE"
        ? `${promocion.valorDescuento}%`
        : formatearPrecio(promocion.valorDescuento),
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
  {
    label: "Recientes",
    order: "reciente",
  },
  {
    label: "Porcentaje",
    order: "porcentaje",
  },
  {
    label: "Importe fijo",
    order: "fijo",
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
    label: "Tipo de descuento, A-Z",
    order: "tipodescuento asc",
  },
  {
    label: "Tipo de descuento, Z-A",
    order: "tipodescuento desc",
  },
  {
    label: "Valor de descuento, menor a mayor",
    order: "valordescuento asc",
  },
  {
    label: "Valor de descuento, mayor a menor",
    order: "valordescuento desc",
  },
  {
    label: "Fecha de inicio, antiguo(a) a reciente",
    order: "fechainicio asc",
  },
  {
    label: "Fecha de inicio, reciente a antiguo(a)",
    order: "fechainicio desc",
  },
];

export const fields = [
  {
    label: "Nombre de la promoción",
    name: "nombre",
    placeholder: "Nombre",
    iconName: "product",
  },
  {
    label: "Valor del descuento",
    name: "valorDescuento",
    type: "number",
    iconName: "price",
  },
  {
    label: "Fecha de inicio",
    name: "fechaInicio",
    type: "date",
    iconName: "date",
  },
  {
    label: "Fecha de fin",
    name: "fechaFin",
    type: "date",
    iconName: "date",
  },
];

export const getSelectFields = (tipoDescuento) => [
  {
    label: "Tipo de descuento",
    name: "tipoDescuento",
    options: [
      {
        order: "PORCENTAJE",
        label: "Porcentaje",
      },
      {
        order: "FIJO",
        label: "Importe fijo",
      },
    ],
    initialValue: tipoDescuento
      ? [
          { order: "PORCENTAJE", label: "Porcentaje" },
          { order: "FIJO", label: "Importe fijo" },
        ].find((opt) => opt.order === tipoDescuento)
      : null,
  },
];

export const validateForm = (form) => {
  let errors = {};

  // Nombre
  if (!form.nombre.trim()) {
    errors.nombre = "El nombre del descuento es obligatorio";
  }

  // Tipo de descuento
  if (!form.tipoDescuento.trim()) {
    errors.tipoDescuento = "Debe seleccionar un tipo de descuento";
  }

  // Valor del descuento
  if (form.valorDescuento <= 0) {
    errors.valorDescuento = "El valor del descuento debe ser mayor que 0";
  }

  // Fecha de inicio
  if (!form.fechaInicio) {
    errors.fechaInicio = "Debe ingresar una fecha de inicio";
  }

  // Fecha de fin
  if (!form.fechaFin) {
    errors.fechaFin = "Debe ingresar una fecha de fin";
  } else if (
    form.fechaInicio &&
    new Date(form.fechaFin) < new Date(form.fechaInicio)
  ) {
    errors.fechaFin =
      "La fecha de fin no puede ser anterior a la fecha de inicio";
  }

  return errors;
};
