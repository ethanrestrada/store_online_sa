import { getEmployeeSession } from "@store/auth";
import { useDispatch } from "react-redux";
import { useNavigate, useParams } from "react-router-dom";
import { useMemo, useState } from "react";
import FormDeTraslado from "../../components/traslado/FormDeTraslado";
import Loader from "../../components/Loader";
import { getInitialForm } from "../../utils/trasladoUtil";
import { buildTransferPayload, buildTransferStatePayload } from "../../utils/trasladoWorkflow";
import { useCreateTrasladoMutation, useGetProductosTrasladoQuery, useGetTrasladoByIdQuery, useUpdateTrasladoMutation } from "../../api/trasladosApi";
import { useGetSucursalBusquedaQuery } from "../../api/sucursalesApi";
import { inventariosApi } from "../../api/inventariosApi";
import { productosApi } from "../../api/productosApi";

function TrasladoForm({ readOnly = false }) {
  const { id } = useParams();
  const session = getEmployeeSession();
  const dispatch = useDispatch();
  const navigate = useNavigate();
  const transferQuery = useGetTrasladoByIdQuery(id, { skip: !id, refetchOnMountOrArgChange: true });
  const detailsQuery = useGetProductosTrasladoQuery(id, { skip: !id, refetchOnMountOrArgChange: true });
  const branchesQuery = useGetSucursalBusquedaQuery({});
  const [createTransfer, createStatus] = useCreateTrasladoMutation();
  const [updateTransfer, updateStatus] = useUpdateTrasladoMutation();
  const [error, setError] = useState("");
  const [success, setSuccess] = useState(false);
  const transfer = transferQuery.currentData;
  const initialValues = useMemo(() => transfer ? {
    ...transfer,
    detalles: (detailsQuery.currentData ?? []).map(p => ({ elementoID: p.productoID, nombre: p.nombreProducto, valor: p.cantidad })),
  } : getInitialForm(), [transfer, detailsQuery.currentData]);

  const onSubmit = async form => {
    if (readOnly) return;
    setError("");
    setSuccess(false);
    try {
      if (id) {
        await updateTransfer(buildTransferStatePayload(transfer, form.estado, session)).unwrap();
        dispatch(inventariosApi.util.resetApiState());
        dispatch(productosApi.util.resetApiState());
        setSuccess(true);
      } else {
        await createTransfer(buildTransferPayload(form)).unwrap();
        navigate("/traslados");
      }
    } catch (err) {
      setError(typeof err.data === "string" ? err.data : err.data?.detail || err.message || "No se pudo guardar el traslado. Consulte su estado antes de reintentar.");
    }
  };
  const queries = [branchesQuery, ...(id ? [transferQuery, detailsQuery] : [])];
  if (queries.some(q => q.isLoading || (q.isFetching && !q.currentData))) return <Loader />;
  if (queries.some(q => q.isError) || (id && !transfer)) return (
    <div role="alert">
      <p>No se pudo cargar el traslado o sus sucursales. Verifique que tenga acceso.</p>
      <button onClick={() => queries.forEach(q => q.refetch())}>Reintentar</button>
    </div>
  );
  return <>
    {error && <p role="alert">{error}</p>}
    {success && <p role="status">Estado del traslado actualizado.</p>}
    <FormDeTraslado key={id || "new"} initialForm={initialValues} transfer={transfer} session={session}
      sucursales={branchesQuery.data ?? []} onSubmit={onSubmit} readOnly={readOnly}
      isSaving={createStatus.isLoading || updateStatus.isLoading || transferQuery.isFetching} />
  </>;
}
export default TrasladoForm;
