import { useParams } from "react-router-dom";
import {
  initialForm,
  validateForm,
  formTableHeader,
  fields,
  getSelectFields,
} from "../../utils/promocionUtil";
import { useMemo, useState } from "react";
import {
  useCreateProductoPromocionMutation,
  useCreatePromocionMutation,
  useDesactivarProductoPromocionMutation,
  useGetProductosPromocionQuery,
  useGetPromocionByIdQuery,
  useUpdatePromocionMutation,
} from "../../api/promocionesApi";
import { useGetBuscarProductosQuery } from "../../api/productosApi";
import ObjectForm from "../../components/collection/ObjectForm";
import IconModal from "../../components/IconModal";
import SuccessMessage from "../../components/SuccessMessage";
import Loader from "../../components/Loader";
import FormLoader from "../../components/FormLoader";

function PromocionForm() {
  const { id } = useParams();
  const isEditPage = Boolean(id && location.pathname.includes("/edit"));

  const [showModal, setShowModal] = useState(false);
  const [modalMessage, setModalMessage] = useState("");
  const [isSuccess, setIsSuccess] = useState(false);
  const [busqueda, setBusqueda] = useState(null);
  const [isLoadingAction, setIsLoadingAction] = useState(false);
  const [isReset, setIsReset] = useState(false);
  const [deletedProducts, setDeletedProducts] = useState([]);

  const {
    data: productos = [],
    isLoading: isLoadingProductos,
    refetch: refetchProductos,
  } = useGetProductosPromocionQuery(id, {
    skip: !id,
  });
  const {
    data: promocionEdit = {},
    isLoading,
    refetch,
  } = useGetPromocionByIdQuery(id, {
    skip: !id,
  });
  const { data: productosBuscar = [] } = useGetBuscarProductosQuery(busqueda, {
    skip: !busqueda,
  });

  const [createPromocion] = useCreatePromocionMutation();
  const [updatePromocion] = useUpdatePromocionMutation();
  const [createProductoPromocion] = useCreateProductoPromocionMutation();
  const [desactivarProductoPromocion] =
    useDesactivarProductoPromocionMutation();

  const initialValues = useMemo(() => {
    if (!promocionEdit || !productos || isLoading || isLoadingProductos)
      return initialForm;

    return {
      ...initialForm,
      nombre: promocionEdit.nombre || "",
      tipoDescuento: promocionEdit.tipoDescuento || "",
      valorDescuento: promocionEdit.valorDescuento || 0,
      fechaInicio: promocionEdit.fechaInicio
        ? promocionEdit.fechaInicio.split("T")[0]
        : new Date().toISOString().split("T")[0],
      fechaFin: promocionEdit.fechaFin
        ? promocionEdit.fechaFin.split("T")[0]
        : new Date(new Date().setDate(new Date().getDate() + 7))
            .toISOString()
            .split("T")[0],
      detalles: productos.map((p) => ({
        id: p.promocionProductoID,
        nombre: p.nombre,
        elementoID: p.productoID,
      })),
    };
  }, [promocionEdit, productos, isLoading, isLoadingProductos]);

  const selectFields = getSelectFields(promocionEdit.tipoDescuento);

  const onSubmit = async (form) => {
    if (
      form.tipoDescuento === "PORCENTAJE" &&
      Number(form.valorDescuento) > 100
    ) {
      setModalMessage("El descuento porcentual no puede ser mayor a 100%");
      setShowModal(true);
      return;
    }

    try {
      setIsLoadingAction(true);
      let { detalles, ...rest } = form;
      let promocion = {
        ...rest,
        fechaInicio: new Date(`${rest.fechaInicio}T00:00:00`).toISOString(),
        fechaFin: new Date(`${rest.fechaFin}T00:00:00`).toISOString(),
      };

      if (isEditPage) {
        let productosNuevos = detalles
          .filter((p) => p.id === undefined)
          .map((p) => ({
            promocionID: id,
            productoID: p.elementoID,
          }));

        if (productosNuevos.length > 0) {
          await createProductoPromocion(productosNuevos).unwrap();
        }

        if (deletedProducts.length > 0) {
          await desactivarProductoPromocion(deletedProducts).unwrap();
        }
        await updatePromocion({ id, ...promocion }).unwrap();

        setDeletedProducts([]);
        refetch();
        refetchProductos();
      } else {
        promocion.productos = detalles.map((p) => ({
          productoID: p.elementoID,
        }));
        await createPromocion(promocion).unwrap();
        Object.assign(form, initialForm);
        setIsReset(true);
      }
      setIsSuccess(true);
    } catch (err) {
      setModalMessage(err.message || "Error al agregar el producto.");
      setShowModal(true);
    } finally {
      setIsLoadingAction(false);
    }
  };

  if (isLoading || isLoadingProductos || !promocionEdit) {
    return <Loader />;
  }

  return (
    <>
      <ObjectForm
        title="Promoción"
        fields={fields}
        initialForm={initialValues}
        validateForm={validateForm}
        isEditPage={isEditPage}
        onSubmit={onSubmit}
        selectFields={selectFields}
        tableConfig={{
          headers: formTableHeader,
          options: productosBuscar.map((p) => ({
            elementoID: p.productoID,
            nombre: p.nombre,
          })),
          setDeletedProducts: setDeletedProducts,
        }}
        imageConfig={false}
        handleBusqueda={(s) => setBusqueda(s)}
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

export default PromocionForm;
