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

  const { data: clienteEdit = {}, isLoading } = useGetClienteByIdQuery(id, {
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

  if (isLoading || !clienteEdit) {
    return <Loader />;
  }

  const onSubmit = async (form) => {
    try {
      setIsLoadingAction(true);
      if (isEditPage) {
        if (form.contrasena && form.contrasena.length < 6) {
          setModalMessage("La nueva contraseña no puede ser menor a 6 digitos");
          setShowModal(true);
        }
        await updateCliente({ id, ...form }).unwrap();
      } else {
        if (!form.contrasena.trim()) {
          setModalMessage("La contraseña es obligatoria.");
          setShowModal(true);
        } else if (form.contrasena.length < 6) {
          setModalMessage("La contraseña no puede ser menor a 6 digitos");
          setShowModal(true);
        }
        await createCliente(form).unwrap();
        Object.assign(form, initialForm);
        setIsReset(true);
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
        validateForm={validateForm}
        isEditPage={isEditPage}
        onSubmit={onSubmit}
        imageConfig={false}
        isReset={isReset}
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
