import QueryError from "../../components/QueryError";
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

  const productsQuery = useGetProductosPromocionQuery(id, { skip: !id });
  const promotionQuery = useGetPromocionByIdQuery(id, { skip: !id, refetchOnMountOrArgChange: true });
  if (productsQuery.isFetching || promotionQuery.isFetching) return <Loader />;
  if (productsQuery.isError || promotionQuery.isError || !promotionQuery.currentData)
    return <QueryError error={promotionQuery.error || productsQuery.error} retry={id ? () => { promotionQuery.refetch(); productsQuery.refetch(); } : undefined} />;
  const promocion = promotionQuery.currentData;
  const productos = productsQuery.currentData ?? [];

  let valorPromocion =
    promocion.tipoDescuento === "PORCENTAJE"
      ? `Descuento del ${promocion.valorDescuento}%.`
      : `Descuento de: ${formatearPrecio(promocion.valorDescuento)}`;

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
      headers={["#", "Producto"]}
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
