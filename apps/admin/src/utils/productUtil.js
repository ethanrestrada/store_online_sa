import { formatearPrecio } from "@store/utils";
export const headers = ["#", "Nombre", "Categoria", "Marca", "Precio", ""];
export const formTableHeader = ["#", "Sucursal", "Inventario"];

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
  precioUnitario: 0,
  imagen: null,
  descripcion: "",
  sku: "",
  marcaID: 0,
  categoriaProductoID: 0,
  imagePreview: null,
  inventario: 0,
  detalles: [],
};

export { formatearPrecio } from "@store/utils";

export function buildRow(producto) {
  return {
    object: {
      id: producto.productoID,
      nombre: producto.nombre,
      img: producto.imagenUrl,
      subtitle: `SKU. ${producto.sku}`,
    },
    categoria: producto.categoriaNombre,
    marca: producto.marcaNombre,
    precio: formatearPrecio(producto.precioUnitario),
  };
}

export function parseProducto(form) {
  return {
    nombre: form.nombre,
    precioUnitario: form.precioUnitario,
    descripcion: form.descripcion,
    sku: form.sku,
    marcaID: form.marcaID,
    categoriaProductoID: form.categoriaProductoID,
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
    label: "Precio, menor a mayor",
    order: "precio asc",
  },
  {
    label: "Precio, mayor a menor",
    order: "precio desc",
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
  { label: "Nombre", iconName: "product", name: "nombre" },
  {
    label: "Precio unitario",
    iconName: "price",
    name: "precioUnitario",
    type: "number",
    min: 0,
    step: 0.01,
  },
  {
    label: "Descripción",
    iconName: "description",
    name: "descripcion",
    alone: true,
  },
  { label: "Sku", iconName: "sku", name: "sku", alone: true },
  {
    label: "Inventario",
    iconName: "category",
    name: "inventario",
    type: "number",
    alone: true,
    min: 0,
  },
];

// selectFields.js
export const getSelectFields = (
  marcas = [],
  categorias = [],
  productoEdit = null
) => [
  {
    label: "Marca",
    name: "marcaID",
    options: marcas.map((m) => ({
      order: m.marcaID,
      label: m.nombre,
    })),
    initialValue: productoEdit
      ? marcas
          .map((m) => ({ order: m.marcaID, label: m.nombre }))
          .find((opt) => opt.order === productoEdit.marca?.marcaID)
      : null,
  },
  {
    label: "Categoría",
    name: "categoriaProductoID",
    options: categorias.map((c) => ({
      order: c.categoriaProductoID,
      label: c.nombre,
    })),
    initialValue: productoEdit
      ? categorias
          .map((c) => ({ order: c.categoriaProductoID, label: c.nombre }))
          .find((opt) => opt.order === productoEdit.categoria?.categoriaID)
      : null,
  },
];

export const validateForm = (form) => {
  let errors = {};

  // Nombre
  if (!form.nombre.trim()) {
    errors.nombre = "El nombre del producto es obligatorio";
  }

  // Precio unitario
  if (form.precioUnitario <= 0) {
    errors.precioUnitario = "El precio debe ser mayor que 0";
  }

  // SKU
  if (!form.sku.trim()) {
    errors.sku = "El SKU es obligatorio";
  } else if (!/^[A-Za-z0-9-]+$/.test(form.sku)) {
    errors.sku = "El SKU solo puede contener letras, números y guiones";
  }

  if (!form.descripcion.trim()) {
    errors.descripcion = "La descripción del producto es obligatorio";
  }

  if (!Number.isSafeInteger(Number(form.inventario)) || Number(form.inventario) < 0) errors.inventario = "El inventario debe ser un entero no negativo.";

  // Marca
  if (!form.marcaID || form.marcaID === 0) {
    errors.marcaID = "Debe seleccionar una marca*";
  }

  // Categoria
  if (!form.categoriaProductoID || form.categoriaProductoID === 0) {
    errors.categoriaProductoID = "Debe seleccionar una categoría de producto*";
  }

  return errors;
};
