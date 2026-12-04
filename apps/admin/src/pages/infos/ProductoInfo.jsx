import QueryError from "../../components/QueryError";
import { getEmployeeSession } from "@store/auth";
import { useParams } from "react-router-dom";
import { useGetProductoByIdQuery } from "../../api/productosApi";
import { formatearPrecio } from "../../utils/productUtil";
import {
  useGetInventarioProductoQuery,
  useGetInventarioProductoSucursalQuery,
} from "../../api/inventariosApi";
import Loader from "../../components/Loader";
import ObjectInfo from "../../components/collection/ObjectInfo";

function ProductoInfo() {
  const sucursalID = getEmployeeSession()?.branchId;

  const { id } = useParams();
  const productQuery = useGetProductoByIdQuery(id, { refetchOnMountOrArgChange: true });
  const inventoryQuery = useGetInventarioProductoSucursalQuery({ productoID: id, sucursalID }, { skip: !sucursalID });
  const inventoriesQuery = useGetInventarioProductoQuery(id);
  if (productQuery.isFetching || inventoryQuery.isFetching || inventoriesQuery.isFetching) return <Loader />;
  if (productQuery.isError || !productQuery.currentData) return <QueryError error={productQuery.error} retry={productQuery.refetch} />;
  if (inventoryQuery.isError || inventoriesQuery.isError || !sucursalID) return <QueryError message="No se pudo consultar el inventario de la sucursal."
    error={inventoryQuery.error || inventoriesQuery.error} retry={sucursalID ? () => { inventoryQuery.refetch(); inventoriesQuery.refetch(); } : undefined} />;
  const producto = productQuery.currentData;
  const inventario = inventoryQuery.currentData;
  const inventarios = inventoriesQuery.currentData ?? [];

  const mainFields = [
    [
      { label: "SKU", value: producto.sku },
      {
        label: "Precio unitario",
        value: formatearPrecio(producto.precioUnitario),
      },
    ],
    [{ label: "Descripción", value: producto.descripcion }],
    [
      { label: "Marca", value: producto.marca?.nombre ?? "Sin marca" },
      { label: "Categoría", value: producto.categoria?.nombre ?? "Sin categoría" },
    ],
    [{ label: "Inventario", value: `${inventario?.stock ?? 0} unidad(es)` }],
  ];

  return (
    <ObjectInfo
      title={producto.nombre}
      fields={mainFields}
      imagen={producto.imagenUrl}
      headers={["#", "Sucursal", "Inventario"]}
      data={inventarios
        .filter((inv) => inv.sucursalID != sucursalID)
        .map((inv) => ({
          id: inv.inventarioID,
          nombre: inv.sucursalNombre,
          valor: inv.stock,
        }))}
    />
  );
}

export default ProductoInfo;
