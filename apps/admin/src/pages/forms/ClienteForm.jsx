import { passwordError, requirePassword } from "../../utils/maintenanceWorkflow";
import { initialForm, validateForm, fields } from "../../utils/clienteUtil";
import ObjectForm from "../../components/collection/ObjectForm";
import IconModal from "../../components/IconModal";
import SuccessMessage from "../../components/SuccessMessage";
import Loader from "../../components/Loader";
import { useParams } from "react-router-dom";
import { useMemo, useState } from "react";
import {
  useCreateClienteMutation,
  useGetClienteByIdQuery,
  useUpdateClienteMutation,
} from "../../api/clientesApi";
import FormLoader from "../../components/FormLoader";

function ClienteForm() {
  const { id } = useParams();

  const [showModal, setShowModal] = useState(false);
  const [modalMessage, setModalMessage] = useState("");
  const [isSuccess, setIsSuccess] = useState(false);
  const [isLoadingAction, setIsLoadingAction] = useState(false);
  const [isReset, setIsReset] = useState(false);

  const isEditPage = Boolean(id && location.pathname.includes("/edit"));

  const { data: clienteEdit = {}, isLoading, isError, refetch } = useGetClienteByIdQuery(id, {
    skip: !id,
  });

  const [createCliente] = useCreateClienteMutation();
  const [updateCliente] = useUpdateClienteMutation();

  const initialValues = useMemo(() => {
    if (!isEditPage || !clienteEdit || isLoading) return initialForm;

    return {
      ...initialForm,
      nombre: clienteEdit.nombre || "",
      direccion: clienteEdit.direccion || "",
      telefono: clienteEdit.telefono || "",
      email: clienteEdit.email || "",
      nombreUsuario: clienteEdit.nombreUsuario || "",
    };
  }, [clienteEdit, isLoading, isEditPage]);

  if (isError) return <p role="alert">No se pudo consultar el cliente. <button onClick={refetch}>Reintentar</button></p>;

  if (isLoading || !clienteEdit) {
    return <Loader />;
  }

  const onSubmit = async (form) => {
    try {
      setIsLoadingAction(true);
      const payload = { ...form, contrasena: requirePassword(form.contrasena, isEditPage) };
      if (isEditPage) {
        await updateCliente({ id, ...payload }).unwrap();
      } else {
        await createCliente(payload).unwrap();
        Object.assign(form, initialForm);
        setIsReset(prev => !prev);
      }
      setIsSuccess(true);
    } catch (err) {
      console.error("Error:", err);
      setModalMessage("Error al agregar el cliente.");
      setShowModal(true);
    } finally {
      setIsLoadingAction(false);
    }
  };

  return (
    <>
      <ObjectForm
        title="Cliente"
        fields={fields}
        initialForm={initialValues}
        validateForm={form => ({ ...validateForm(form), ...(passwordError(form.contrasena, isEditPage) ? { contrasena: passwordError(form.contrasena, isEditPage) } : {}) })}
        isEditPage={isEditPage}
        onSubmit={onSubmit}
        imageConfig={false}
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

export default ClienteForm;
