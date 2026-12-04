import { useMemo, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { useGetCategoryAdminQuery, useSaveCategoryMutation } from "../../api/mantenimientoApi";
import ObjectForm from "../../components/collection/ObjectForm";
const blank = { nombre: "" };
export default function CategoriaForm({ readOnly = false }) {
  const { id } = useParams();
  const navigate = useNavigate();
  const query = useGetCategoryAdminQuery(id, { skip: !id, refetchOnMountOrArgChange: true });
  const form = useMemo(() => query.currentData ? { nombre: query.currentData.nombre } : blank, [query.currentData]);
  const [save, status] = useSaveCategoryMutation();
  const [error, setError] = useState("");
  if (query.isLoading) return <p role="status">Cargando categoría…</p>;
  if (id && (query.isError || !query.currentData)) return <p role="alert">No se pudo consultar la categoría. <button onClick={query.refetch}>Reintentar</button></p>;
  const onSubmit = async value => {
    if (readOnly) return;
    setError("");
    try { await save({ id, nombre: value.nombre.trim() }).unwrap(); navigate("/categorias"); }
    catch (err) { setError(err.data?.mensaje || "No se pudo guardar la categoría."); }
  };
  return <>{error && <p role="alert">{error}</p>}
    <ObjectForm title={readOnly ? "Consultar categoría" : "Categoría"} fields={[{ name: "nombre", label: "Nombre" }]} initialForm={form}
      validateForm={value => value.nombre.trim() ? {} : { nombre: "El nombre es obligatorio." }} onSubmit={onSubmit}
      isEditPage={!!id} readOnly={readOnly} disabled={status.isLoading} />
  </>;
}
