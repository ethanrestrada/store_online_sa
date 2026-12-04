import { employeePayload, passwordError } from "../../utils/maintenanceWorkflow";
import { getEmployeeSession } from "@store/auth";
import {
  initialForm,
  validateForm,
  fields,
  getSelectFields,
} from "../../utils/usuarioUtil";
import ObjectForm from "../../components/collection/ObjectForm";
import IconModal from "../../components/IconModal";
import SuccessMessage from "../../components/SuccessMessage";
import Loader from "../../components/Loader";
import { useParams } from "react-router-dom";
import { useMemo, useState } from "react";
import {
  useCreateUsuarioMutation,
  useGetUsuarioByIdQuery,
  useUpdateUsuarioMutation,
} from "../../api/usuariosApi";
import { uploadImage } from "../../utils/uploadImage";
import FormLoader from "../../components/FormLoader";

function UsuarioForm() {
  const { id } = useParams();
  const isEditPage = Boolean(id && location.pathname.includes("/edit"));
  const sucursalID = getEmployeeSession()?.branchId;

  const [showModal, setShowModal] = useState(false);
  const [modalMessage, setModalMessage] = useState("");
  const [isSuccess, setIsSuccess] = useState(false);
  const [isLoadingAction, setIsLoadingAction] = useState(false);
  const [isReset, setIsReset] = useState(false);

  const {
    data: usuarioEdit,
    isError,
    isLoading,
    refetch,
  } = useGetUsuarioByIdQuery(id, {
    skip: !id,
  });

  const [createUsuario] = useCreateUsuarioMutation();
  const [updateUsuario] = useUpdateUsuarioMutation();

  const initialValues = useMemo(() => {
    if (!id || !usuarioEdit || isLoading) return initialForm;

    return {
      ...initialForm,
      nombre: usuarioEdit.nombre || "",
      nombreUsuario: usuarioEdit.nombreUsuario || "",
      email: usuarioEdit.email || "",
      imagePreview: usuarioEdit.imagenUrl,
      rolID: usuarioEdit.rol?.rolID || 0,
    };
  }, [id, usuarioEdit, isLoading]);

  const selectFields = getSelectFields(usuarioEdit?.rol?.rolID);

  const onSubmit = async (form) => {
    try {
      setIsLoadingAction(true);
      const payload = await employeePayload(form, isEditPage ? usuarioEdit : null, sucursalID, uploadImage);
      if (isEditPage) { await updateUsuario({ id, ...payload }).unwrap(); refetch(); }
      else { await createUsuario(payload).unwrap(); setIsReset(prev => !prev); }
      setIsSuccess(true);
    } catch (err) {
      setModalMessage(err.data?.mensaje || err.message || "No se pudo guardar el usuario.");
      setShowModal(true);
    } finally {
      setIsLoadingAction(false);
    }
  };

  if (isError) return <p role="alert">No se pudo consultar el usuario. <button onClick={refetch}>Reintentar</button></p>;

  if (isLoading || (id && !usuarioEdit)) {
    return <Loader />;
  }

  return (
    <>
      <ObjectForm
        title="Usuario"
        fields={fields}
        initialForm={initialValues}
        validateForm={form => ({ ...validateForm(form), ...(passwordError(form.contrasena, isEditPage) ? { contrasena: passwordError(form.contrasena, isEditPage) } : {}) })}
        isEditPage={isEditPage}
        onSubmit={onSubmit}
        selectFields={selectFields}
        imageConfig={true}
        isReset={isReset}
        disabled={isLoadingAction}
      />
      {isLoadingAction && <FormLoader />}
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

export default UsuarioForm;
