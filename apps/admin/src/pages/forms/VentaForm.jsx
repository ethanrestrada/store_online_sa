import { getEmployeeSession } from "@store/auth";
import { useMemo, useState } from "react";
import { useDispatch } from "react-redux";
import { useNavigate, useParams } from "react-router-dom";
import { useGetPerfilQuery } from "../../api/usuariosApi";
import { useGetSucursalBusquedaQuery } from "../../api/sucursalesApi";
import { useCreateVentaMutation, useGetVentaByIdQuery, useUpdateVentaMutation } from "../../api/ventasApi";
import { inventariosApi } from "../../api/inventariosApi";
import { productosApi } from "../../api/productosApi";
import { buildSaleCreatePayload, buildSaleUpdatePayload, initialSaleForm, saleToForm } from "../../utils/ventaWorkflow";
import FormDeVenta from "../../components/venta/FormDeVenta";
import Loader from "../../components/Loader";

function VentaForm({ readOnly = false }) {
  const { id } = useParams();
  const branchId = getEmployeeSession()?.branchId;
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const saleQuery = useGetVentaByIdQuery(id, { skip: !id, refetchOnMountOrArgChange: true });
  const profileQuery = useGetPerfilQuery(undefined, { skip: !!id });
  const branchesQuery = useGetSucursalBusquedaQuery({});
  const [createSale, createStatus] = useCreateVentaMutation();
  const [updateSale, updateStatus] = useUpdateVentaMutation();
  const [error, setError] = useState("");
  const [success, setSuccess] = useState(false);
  const sale = saleQuery.currentData;
  const initialValues = useMemo(() => sale ? saleToForm(sale) : initialSaleForm(branchId), [sale, branchId]);
  const onSubmit = async form => {
    if (readOnly) return;
    setError("");
    setSuccess(false);
    try {
      if (sale) {
        await updateSale(buildSaleUpdatePayload(form, sale)).unwrap();
        dispatch(inventariosApi.util.resetApiState());
        dispatch(productosApi.util.resetApiState());
        setSuccess(true);
      } else {
        await createSale(buildSaleCreatePayload(form)).unwrap();
        navigate("/ventas");
      }
    } catch (err) {
      setError(typeof err.data === "string" ? err.data : err.data?.mensaje || err.message ||
        "No se pudo confirmar el guardado. Consulte el estado de la venta antes de reintentar.");
    }
  };
  const queries = [branchesQuery, id ? saleQuery : profileQuery];
  if (queries.some(q => q.isLoading || (q.isFetching && !q.currentData))) return <Loader />;
  if (queries.some(q => q.isError) || (id && !sale)) return <div role="alert">
    <p>No se pudo consultar la venta o sus datos. Verifique que tenga acceso a la sucursal.</p>
    <button onClick={() => queries.forEach(q => q.refetch())}>Reintentar</button>
  </div>;
  const branchName = branchesQuery.data?.find(s => s.sucursalID === initialValues.sucursalID)?.nombre || `Sucursal ${initialValues.sucursalID}`;
  return <>
    {error && <p role="alert">{error}</p>}
    {success && <p role="status">Venta guardada. Precios y total actualizados por el servidor.</p>}
    <FormDeVenta key={`${id || "new"}:${readOnly}`} initialForm={initialValues} sale={sale} readOnly={readOnly}
      onSubmit={onSubmit} branchName={branchName} employeeName={sale?.usuario?.nombre || profileQuery.data?.nombre || "Sin empleado registrado"}
      isSaving={createStatus.isLoading || updateStatus.isLoading || saleQuery.isFetching} />
  </>;
}
export default VentaForm;
