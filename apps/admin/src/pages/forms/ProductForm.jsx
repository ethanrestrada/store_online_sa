import {
  initialForm,
  validateForm,
  fields,
  getSelectFields,
  parseProducto,
} from "../../utils/productUtil";
import { useMemo, useState } from "react";
import { useGetCategoriasQuery } from "../../api/categoriasApi";
import { useGetMarcasQuery } from "../../api/marcasApi";
import { useParams } from "react-router-dom";
import {
  useCreateProductoMutation,
  useGetProductoByIdQuery,
  useUpdateProductoMutation,
} from "../../api/productosApi";
import {
  useCreateInventarioMutation,
  useGetInventarioProductoSucursalQuery,
  useUpdateInventarioMutation,
} from "../../api/inventariosApi";
import ObjectForm from "../../components/collection/ObjectForm";
import IconModal from "../../components/IconModal";
import SuccessMessage from "../../components/SuccessMessage";
import Loader from "../../components/Loader";
import { uploadImage } from "../../utils/uploadImage";
import FormLoader from "../../components/FormLoader";

function ProductoForm() {
  const { id } = useParams();
  const user = JSON.parse(localStorage.getItem("user"));
  const sucursalID = user?.sucursal.sucursalID;

  const [showModal, setShowModal] = useState(false);
  const [modalMessage, setModalMessage] = useState("");
  const [isSuccess, setIsSuccess] = useState(false);
  const [isLoadingAction, setIsLoadingAction] = useState(false);
  const [isReset, setIsReset] = useState(false);
  const isEditPage = Boolean(id && location.pathname.includes("/edit"));

  const { data: categorias = [] } = useGetCategoriasQuery();
  const { data: marcas = [] } = useGetMarcasQuery();
  const {
    data: inventario = {},
    isLoading: isLoadingInventario,
    refetch: refetchInventario,
  } = useGetInventarioProductoSucursalQuery(
    { productoID: id, sucursalID },
    { skip: !id }
  );
  const {
    data: productoEdit = {},
    isLoading,
    refetch,
  } = useGetProductoByIdQuery(id, {
    skip: !id,
  });

  const [updateProducto] = useUpdateProductoMutation();
  const [createProducto] = useCreateProductoMutation();
  const [createInventario] = useCreateInventarioMutation();
  const [updateInventario] = useUpdateInventarioMutation();

  const initialValues = useMemo(() => {
    if (!productoEdit || !inventario || isLoading || isLoadingInventario)
      return initialForm;

    return {
      ...initialForm,
      nombre: productoEdit.nombre || "",
      precioUnitario: productoEdit.precioUnitario || 0,
      descripcion: productoEdit.descripcion || "",
      sku: productoEdit.sku || "",
      marcaID: productoEdit.marca?.marcaID || 0,
      categoriaProductoID: productoEdit.categoria?.categoriaID || 0,
      imagePreview: productoEdit.imagenUrl,
      inventario: inventario.stock || 0,
      inventarioID: inventario.inventarioID || 0,
    };
  }, [productoEdit, inventario, isLoading, isLoadingInventario]);

  const selectFields = getSelectFields(marcas, categorias, productoEdit);

  const onSubmit = async (form) => {
    try {
      setIsLoadingAction(true);
      let imagenUrl = "";
      let producto = parseProducto(form);

      if (isEditPage) {
        producto.imagenUrl = form.imagePreview;

        if (form.imagen instanceof File) {
          imagenUrl = await uploadImage(form.imagen, "iamges", "productos");
          producto.imagenUrl = imagenUrl;
          form.imagePreview = imagenUrl;
        }

        if (form.inventarioID > 0) {
          await updateInventario([
            {
              inventarioID: form.inventarioID,
              stock: form.inventario,
            },
          ]);
        } else {
          await createInventario([
            {
              productoID: id,
              sucursalID,
              stock: form.inventario,
            },
          ]);
        }

        await updateProducto({ id, ...producto }).unwrap();
        refetch();
        refetchInventario();
      } else {
        if (!(form.imagen instanceof File)) {
          setModalMessage("La imagen del producto es obligatoria.");
          setShowModal(true);
          return;
        }
        imagenUrl = await uploadImage(form.imagen, "iamges", "productos");
        producto.imagenUrl = imagenUrl;
        producto.inventarios = [
          {
            sucursalID,
            stock: form.inventario,
          },
        ];

        await createProducto(producto).unwrap();
        Object.assign(form, initialForm);
        setIsReset(true);
      }

      setIsSuccess(true);
    } catch (err) {
      console.error("Error:", err);
      setModalMessage(err.message || "Error al agregar el producto.");
      setShowModal(true);
    } finally {
      setIsLoadingAction(false);
    }
  };

  if (isLoading || isLoadingInventario || !productoEdit) {
    return <Loader />;
  }

  return (
    <>
      <ObjectForm
        title="Producto"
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

export default ProductoForm;
