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
  const user = JSON.parse(localStorage.getItem("user"));
  const sucursalID = user?.sucursal.sucursalID;

  const { id } = useParams();
  const { data: producto, isLoading } = useGetProductoByIdQuery(id);
  const { data: inventario = {}, isLoading: isLoadingInventario } =
    useGetInventarioProductoSucursalQuery({ productoID: id, sucursalID });
  const { data: inventarios = [], isLoading: isLoadingInventarios } =
    useGetInventarioProductoQuery(id);

  if (isLoading || isLoadingInventario || isLoadingInventarios)
    return <Loader />;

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
      { label: "Marca", value: producto.marca.nombre },
      { label: "Categoría", value: producto.categoria.nombre },
    ],
    [{ label: "Inventario", value: `${inventario.stock} unidad(es)` }],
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
