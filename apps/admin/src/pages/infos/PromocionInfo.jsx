import { useParams } from "react-router-dom";
import {
  useGetProductosPromocionQuery,
  useGetPromocionByIdQuery,
} from "../../api/promocionesApi";
import ObjectInfo from "../../components/collection/ObjectInfo";
import Loader from "../../components/Loader";
import { formatearFecha } from "../../utils/logUtil";
import { formatearPrecio } from "../../utils/promocionUtil";

function PromocionInfo() {
  const { id } = useParams();

  const { data: productos = [], isLoading: isLoadingProductos } =
    useGetProductosPromocionQuery(id, {
      skip: !id,
    });
  const { data: promocion = {}, isLoading } = useGetPromocionByIdQuery(id, {
    skip: !id,
  });

  if (isLoading || isLoadingProductos) return <Loader />;

  let valorPromocion =
    promocion.tipoDescuento === "PORCENTAJE"
      ? `Descuento del ${promocion.valorDescuento}%.`
      : `Nuevo precio de: ${formatearPrecio(promocion.valorDescuento)}`;

  const mainFields = [
    [
      {
        label: "Fecha de inicio",
        value: formatearFecha(promocion.fechaInicio),
      },
      {
        label: "Fecha de fin",
        value: formatearFecha(promocion.fechaFin),
      },
    ],
    // [{ label: "Descripción", value: promocion.descripcion }],
    [
      { label: "Valor de la promoción", value: valorPromocion },
      // { label: "Categoría", value: promocion.valorDescuento },
    ],
    // [{ label: "Inventario", value: `${promocion.stock} unidad(es)` }],
  ];

  return (
    <ObjectInfo
      title={promocion.nombre}
      fields={mainFields}
      imagen="https://nwsuezrjwffiuaftiwhj.supabase.co/storage/v1/object/public/iamges/defaults/promocion_default.jpg"
      headers={["#", "Sucursal", "Inventario"]}
      data={productos
        // .filter((inv) => inv.sucursalID != sucursalID)
        .map((p) => ({
          id: p.productoID,
          nombre: p.nombre,
        }))}
    />
  );
}

export default PromocionInfo;
