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
  const user = JSON.parse(localStorage.getItem("user"));
  const sucursalID = user?.sucursal.sucursalID;

  const [showModal, setShowModal] = useState(false);
  const [modalMessage, setModalMessage] = useState("");
  const [isSuccess, setIsSuccess] = useState(false);
  const [isLoadingAction, setIsLoadingAction] = useState(false);
  const [isReset, setIsReset] = useState(false);

  const {
    data: usuarioEdit = {},
    isLoading,
    refetch,
  } = useGetUsuarioByIdQuery(id, {
    skip: !id,
  });

  const [createUsuario] = useCreateUsuarioMutation();
  const [updateUsuario] = useUpdateUsuarioMutation();

  const initialValues = useMemo(() => {
    if (!usuarioEdit || isLoading) return initialForm;

    return {
      ...initialForm,
      nombre: usuarioEdit.nombre || "",
      nombreUsuario: usuarioEdit.nombreUsuario || "",
      email: usuarioEdit.email || "",
      imagePreview: usuarioEdit.imagenUrl,
      rolID: usuarioEdit.rol?.rolID || 0,
    };
  }, [usuarioEdit, isLoading]);

  const selectFields = getSelectFields(usuarioEdit.rol?.rolID);

  const onSubmit = async (form) => {
    let imagenUrl =
      "https://nwsuezrjwffiuaftiwhj.supabase.co/storage/v1/object/public/iamges/usuarios/user.svg";

    if (form.imagen instanceof File) {
      console.log("subida");
      imagenUrl = await uploadImage(form.imagen, "iamges", "usuarios");
    }

    delete form.imagen;
    form.imagenUrl = imagenUrl;
    form.sucursalID = sucursalID;

    try {
      setIsLoadingAction(true);

      if (isEditPage) {
        if (form.contrasena && form.contrasena.length < 6) {
          setModalMessage("La nueva contraseña no puede ser menor a 6 digitos");
          setShowModal(true);
        }
        await updateUsuario({ id, ...form }).unwrap();
        refetch();
      } else {
        // Contraseña
        if (!form.contrasena.trim()) {
          setModalMessage("La contraseña es obligatoria.");
          setShowModal(true);
        } else if (form.contrasena.length < 6) {
          setModalMessage("La contraseña no puede ser menor a 6 digitos");
          setShowModal(true);
        }

        await createUsuario(form).unwrap();
        Object.assign(form, initialForm);
        setIsReset(true);
      }
      setIsSuccess(true);
    } catch {
      setModalMessage("Error al agregar el usuario.");
      setShowModal(true);
    } finally {
      setIsLoadingAction(false);
    }
  };

  if (isLoading || !usuarioEdit) {
    return <Loader />;
  }

  return (
    <>
      <ObjectForm
        title="Usuario"
        fields={fields}
        initialForm={initialValues}
        validateForm={validateForm}
        isEditPage={isEditPage}
        onSubmit={onSubmit}
        selectFields={selectFields}
        imageConfig={true}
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

export default UsuarioForm;
