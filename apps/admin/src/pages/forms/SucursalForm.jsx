import { useMemo, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { useGetSucursalByIdQuery } from "../../api/sucursalesApi";
import { useSaveBranchMutation } from "../../api/mantenimientoApi";
import ObjectForm from "../../components/collection/ObjectForm";
import { fields, initialForm, validateForm } from "../../utils/sucursalUtil";

export default function SucursalForm({ readOnly = false }) {
  const { id } = useParams();
  const navigate = useNavigate();
  const query = useGetSucursalByIdQuery(id, { skip: !id, refetchOnMountOrArgChange: true });
  const [save, status] = useSaveBranchMutation();
  const [error, setError] = useState("");
  const form = useMemo(() => query.currentData ? { ...initialForm, ...query.currentData } : initialForm, [query.currentData]);
  if (query.isLoading) return <p role="status">Cargando sucursal…</p>;
  if (id && (query.isError || !query.currentData)) return <p role="alert">No se pudo consultar la sucursal. <button onClick={query.refetch}>Reintentar</button></p>;
  const onSubmit = async value => {
    if (readOnly) return;
    setError("");
    try {
      await save({ id, nombre: value.nombre, direccion: value.direccion, telefono: value.telefono, email: value.email, imagenUrl: value.imagenUrl || "" }).unwrap();
      navigate("/sucursales");
    } catch (err) { setError(err.data?.mensaje || "No se pudo guardar la sucursal."); }
  };
  return <>
    {error && <p role="alert">{error}</p>}
    <ObjectForm title={readOnly ? "Consultar sucursal" : "Sucursal"} initialForm={form} validateForm={validateForm} onSubmit={onSubmit}
      isEditPage={!!id} readOnly={readOnly} disabled={status.isLoading} fields={[...fields, { label: "URL de imagen (opcional)", name: "imagenUrl", type: "url" }]} />
  </>;
}
