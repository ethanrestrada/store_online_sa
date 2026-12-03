import {
  initialForm,
  validateForm,
  getSelectFields,
  formTableHeader,
} from "../../utils/ventaUtil";
import { useMemo, useState } from "react";
import { useParams } from "react-router-dom";
import IconModal from "../../components/IconModal";
import SuccessMessage from "../../components/SuccessMessage";
import Loader from "../../components/Loader";
import FormLoader from "../../components/FormLoader";
import {
  useCreateProductoVentaMutation,
  useCreateVentaMutation,
  useDesactivarProductoVentaMutation,
  useGetProductosVentaQuery,
  useGetSerieQuery,
  useGetVentaByIdQuery,
  useUpdateVentaMutation,
} from "../../api/ventasApi";
import { useGetBuscarClientesQuery } from "../../api/clientesApi";
import { useGetBuscarProductosVentaQuery } from "../../api/productosApi";
import FormDeVenta from "../../components/venta/FormDeVenta";
import { formatearPrecio } from "../../utils/productUtil";

function VentaForm() {
  const { id } = useParams();
  const user = JSON.parse(localStorage.getItem("user"));
  const sucursalID = user?.sucursal.sucursalID;
  const isEditPage = Boolean(id && location.pathname.includes("/edit"));

  const [busqueda, setBusqueda] = useState(null);
  const [busquedaProducto, setBusquedaProducto] = useState(null);
  const [cliente, setCliente] = useState("");

  const [isLoadingAction, setIsLoadingAction] = useState(false);
  const [showModal, setShowModal] = useState(false);
  const [modalMessage, setModalMessage] = useState("");
  const [isSuccess, setIsSuccess] = useState(false);
  const [deletedProducts, setDeletedProducts] = useState([]);

  const {
    data: ventaEdit,
    isLoading,
    refetch,
  } = useGetVentaByIdQuery(id, {
    skip: !id,
  });

  const { data: clientesBuscar = [] } = useGetBuscarClientesQuery(busqueda, {
    skip: !busqueda,
  });
  const { data: productosBuscar = [] } = useGetBuscarProductosVentaQuery(
    { busqueda: busquedaProducto, sucursalId: sucursalID },
    {
      skip: !busquedaProducto,
    }
  );
  const {
    data: serie = "",
    isLoading: isLoadingSerie,
    refetch: refetchSerie,
  } = useGetSerieQuery(undefined, { skip: !!id });
  const {
    data: productos = [],
    isLoading: isLoadingProductos,
    refetch: refetchProductos,
  } = useGetProductosVentaQuery(id, {
    skip: !id,
  });

  const [createVenta] = useCreateVentaMutation();
  const [updateVenta] = useUpdateVentaMutation();
  const [createProductoVenta] = useCreateProductoVentaMutation();
  const [desactivarProductoVenta] = useDesactivarProductoVentaMutation();

  const initialValues = useMemo(() => {
    if (!ventaEdit || isLoading || isLoadingProductos) return initialForm;

    setCliente(ventaEdit.cliente.nombre);

    return {
      ...initialForm,
      usuario: ventaEdit.usuario?.nombre || null,
      usuarioID: ventaEdit.usuario?.usuarioID || null,
      estado: ventaEdit.estado || "PENDIENTE",
      serie: ventaEdit.serie,
      clienteID: ventaEdit.cliente.clienteID || 0,
      fecha: ventaEdit.fecha
        ? ventaEdit.fecha.split("T")[0]
        : new Date(new Date().setDate(new Date().getDate() + 7))
            .toISOString()
            .split("T")[0],
      detalles: productos.map((p) => ({
        id: p.detalleVentaID,
        nombre: p.producto.nombre,
        valor: p.cantidad,
        elementoID: p.producto.productoID,
        precioOriginal: p.precioOriginal,
        precioDescuento: p.promocion ? p.precioUnitario : "N/A",
        precioFinal: p.precioUnitario ?? null,
        promo: p.promocion
          ? p.promocion.tipoDescuento === "PORCENTAJE"
            ? `${p.promocion.valorDescuento}%`
            : formatearPrecio(p.promocion.valorDescuento)
          : "N/A",
      })),
    };
  }, [ventaEdit, isLoading, isLoadingProductos, productos]);

  const selectField = getSelectFields(ventaEdit?.estado, isEditPage);

  const onSubmit = async (form) => {
    if (form.detalles.length === 0) {
      setModalMessage("Agregue al menos un producto a la venta.");
      setShowModal(true);
      return;
    }

    let venta = {
      total: 0,
      fecha: new Date(`${form.fecha}T00:00:00`).toISOString(),
    };

    let detalles = form.detalles?.map((d) => ({
      cantidad: d.valor,
      precioUnitario: d.precioFinal,
      promocionID: d.promocionID,
      productoID: d.elementoID,
      subtotal: (d.valor * d.precioFinal).toFixed(2),
      precioOriginal: d.precioOriginal,
    }));

    const total = detalles
      .reduce((acum, item) => acum + item.cantidad * item.precioUnitario, 0)
      .toFixed(2);

    try {
      setIsLoadingAction(true);

      if (isEditPage) {
        if (!form.usuarioID) {
          venta.usuarioID = user.usuarioID;
        } else {
          venta.usuarioID = form.usuarioID;
        }

        let productosNuevos = form.detalles
          .filter((p) => p.id === undefined)
          .map((p) => ({
            ventaID: id,
            productoID: p.elementoID,
            cantidad: p.valor,
            precioUnitario: p.precioFinal,
            promocionID: p.promocionID,
            precioOriginal: p.precioOriginal,
            subtotal: (p.valor * p.precioFinal).toFixed(2),
          }));

        if (productosNuevos.length > 0)
          await createProductoVenta(productosNuevos).unwrap();

        if (deletedProducts.length > 0)
          await desactivarProductoVenta(deletedProducts).unwrap();

        venta.total = total;
        venta.estado = form.estado;
        venta.sucursalID = sucursalID;
        venta.serie = form.serie;
        await updateVenta({ id, ...venta }).unwrap();

        setDeletedProducts([]);
        refetch();
        refetchProductos();
      } else {
        venta.total = total;
        venta.sucursalID = sucursalID;
        venta.usuarioID = user.usuarioID;
        venta.detalles = detalles;
        venta.clienteID = form.clienteID;

        await createVenta(venta).unwrap();
        Object.assign(form, initialForm);
        refetchSerie();
      }

      setIsSuccess(true);
    } catch {
      setModalMessage("Error al agregar la venta.");
      setShowModal(true);
    } finally {
      setIsLoadingAction(false);
    }
  };

  if (isEditPage) {
    if (isLoading || !ventaEdit || isLoadingProductos) return <Loader />;
  } else {
    if (isLoadingSerie) return <Loader />;
  }

  return (
    <>
      <FormDeVenta
        initialForm={initialValues}
        validateForm={validateForm}
        onSubmit={onSubmit}
        isEditPage={isEditPage}
        user={user}
        selectField={selectField[0]}
        productosBuscar={productosBuscar}
        clientesBuscar={clientesBuscar}
        serie={ventaEdit ? ventaEdit.serie : serie}
        cliente={cliente}
        setCliente={setCliente}
        setBusqueda={setBusqueda}
        setBusquedaProducto={setBusquedaProducto}
        formTableHeader={formTableHeader}
        setDeletedProducts={setDeletedProducts}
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

export default VentaForm;
