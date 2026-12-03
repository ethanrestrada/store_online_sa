import {
  initialForm,
  validateForm,
  formTableHeader,
  fields,
} from "../../utils/sucursalUtil";
import { useParams } from "react-router-dom";
import { useMemo, useState } from "react";
import { useGetInventarioSucursalQuery } from "../../api/inventariosApi";
import { useGetSucursalByIdQuery } from "../../api/sucursalesApi";
import ObjectForm from "../../components/collection/ObjectForm";
import IconModal from "../../components/IconModal";
import SuccessMessage from "../../components/SuccessMessage";
import Loader from "../../components/Loader";
import { useGetProductoSucursalQuery } from "../../api/productosApi";

function SucursalForm() {
  const { id } = useParams();

  const [showModal, setShowModal] = useState(false);
  const [modalMessage] = useState("");
  const [isSuccess, setIsSuccess] = useState(false);
  const isEditPage = Boolean(id && location.pathname.includes("/edit"));

  const { data: productos = [] } = useGetProductoSucursalQuery({
    sucursalId: id ?? null,
  });
  const { data: inventarios = [], isLoading: isLoadingInventario } =
    useGetInventarioSucursalQuery(id, { skip: !id });

  const { data: sucursalEdit = {}, isLoading } = useGetSucursalByIdQuery(id, {
    skip: !id,
  });

  const initialValues = useMemo(() => {
    if (!sucursalEdit || !inventarios || isLoading || isLoadingInventario)
      return initialForm;

    return {
      ...initialForm,
      nombre: sucursalEdit.nombre || "",
      direccion: sucursalEdit.direccion || "",
      telefono: sucursalEdit.telefono || "",
      email: sucursalEdit.email || "",
      imagenUrl: null,
      imagePreview: sucursalEdit.imagenUrl || null,
      detalles: inventarios.map((i) => ({
        id: i.inventarioID,
        nombre: i.productoNombre,
        elementoID: i.productoID,
        valor: i.stock,
      })),
    };
  }, [sucursalEdit, inventarios, isLoading, isLoadingInventario]);

  if (isLoading || isLoadingInventario || !sucursalEdit) {
    return <Loader />;
  }

  return (
    <>
      <ObjectForm
        title="Sucursal"
        fields={fields}
        initialForm={initialValues}
        validateForm={validateForm}
        isEditPage={isEditPage}
        // onSubmit={onSubmit}
        tableConfig={{
          headers: formTableHeader,
          options: productos.map((p) => ({
            elementoID: p.productoID,
            nombre: p.nombre,
          })),
        }}
        imageConfig={true}
      />

      {showModal && (
        <IconModal
          title="Error al guardar"
          variant="error"
          onClose={() => setShowModal(false)}
          message={modalMessage}
        />
      )}
      {isSuccess && <SuccessMessage onClose={() => setIsSuccess(false)} />}
    </>
  );
}

export default SucursalForm;
