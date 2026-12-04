import { useParams } from "react-router-dom";
import { useMemo, useState } from "react";
import ObjectForm from "../../components/collection/ObjectForm";
import IconModal from "../../components/IconModal";
import SuccessMessage from "../../components/SuccessMessage";
import Loader from "../../components/Loader";
import { uploadImage } from "../../utils/uploadImage";
import FormLoader from "../../components/FormLoader";
import { fields, initialForm, validateForm } from "../../utils/marcaUtil";
import {
  useCreateMarcaMutation,
  useGetMarcaByIdQuery,
  useUpdateMarcaMutation,
} from "../../api/marcasApi";

function MarcaForm() {
  const { id } = useParams();
  const isEditPage = Boolean(id && location.pathname.includes("/edit"));

  const [showModal, setShowModal] = useState(false);
  const [modalMessage, setModalMessage] = useState("");
  const [isSuccess, setIsSuccess] = useState(false);
  const [isLoadingAction, setIsLoadingAction] = useState(false);
  const [isReset, setIsReset] = useState(false);

  const {
    data: marcaEdit,
    isLoading,
    isError,
    refetch,
  } = useGetMarcaByIdQuery(id, { skip: !id });

  const [createMarca] = useCreateMarcaMutation();
  const [updateMarca] = useUpdateMarcaMutation();

  const initialValues = useMemo(() => {
    if (!marcaEdit || isLoading) return initialForm;

    return {
      ...initialForm,
      nombre: marcaEdit.nombre || "",
      imagePreview: marcaEdit.imagenUrl,
    };
  }, [marcaEdit, isLoading]);

  const onSubmit = async (form) => {
    try {
      setIsLoadingAction(true);
      let imagenUrl = "";
      form.imagenUrl = form.imagePreview;

      if (isEditPage) {
        if (form.imagen instanceof File) {
          imagenUrl = await uploadImage(form.imagen, "iamges", "marcas");
          form.imagenUrl = imagenUrl;
          form.imagePreview = imagenUrl;
        }

        delete form.imagen;
        await updateMarca({ id, ...form }).unwrap();
        refetch();
      } else {
        if (!(form.imagen instanceof File)) {
          setModalMessage("La imagen de la marca es obligatoria.");
          setShowModal(true);
          return;
        }

        imagenUrl = await uploadImage(form.imagen, "iamges", "marcas");
        form.imagenUrl = imagenUrl;

        delete form.imagen;
        await createMarca(form).unwrap();
        setIsReset(prev => !prev);
      }
      setIsSuccess(true);
    } catch {
      setModalMessage("Error al agregar la marca.");
      setShowModal(true);
    } finally {
      setIsLoadingAction(false);
    }
  };

  if (isError) return <p role="alert">No se pudo consultar la marca. <button onClick={refetch}>Reintentar</button></p>;
  if (isLoading || (id && !marcaEdit)) {
    return <Loader />;
  }

  return (
    <>
      <ObjectForm
        title="Marca"
        fields={fields}
        initialForm={initialValues}
        validateForm={validateForm}
        isEditPage={isEditPage}
        onSubmit={onSubmit}
        imageConfig={true}
        disabled={isLoadingAction}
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

export default MarcaForm;
