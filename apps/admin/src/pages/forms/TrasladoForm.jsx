import IconModal from "../../components/IconModal";
import SuccessMessage from "../../components/SuccessMessage";
import Loader from "../../components/Loader";
import FormLoader from "../../components/FormLoader";
import { useParams } from "react-router-dom";
import { useMemo, useState } from "react";
import FormDeTraslado from "../../components/traslado/FormDeTraslado";
import {
  getSelectEstado,
  initialForm,
  validateForm,
  formTableHeader,
} from "../../utils/trasladoUtil";
import {
  useCreateTrasladoMutation,
  useGetProductosTrasladoQuery,
  useGetSerieTrasladoQuery,
  useGetTrasladoByIdQuery,
  useUpdateTrasladoMutation,
} from "../../api/trasladosApi";
import { useGetSucursalBusquedaQuery } from "../../api/sucursalesApi";

function TrasladoForm() {
  const { id } = useParams();
  const user = JSON.parse(localStorage.getItem("user"));
  const sucursalID = user?.sucursal.sucursalID;
  const isEditPage = Boolean(id && location.pathname.includes("/edit"));

  const [isLoadingAction, setIsLoadingAction] = useState(false);
  const [showModal, setShowModal] = useState(false);
  const [modalMessage, setModalMessage] = useState("");
  const [isSuccess, setIsSuccess] = useState(false);

  const {
    data: trasladoEdit,
    isLoading,
    refetch,
  } = useGetTrasladoByIdQuery(id, {
    skip: !id,
  });

  const {
    data: serie = "",
    isLoading: isLoadingSerie,
    refetch: refetchSerie,
  } = useGetSerieTrasladoQuery(undefined, { skip: !!id });

  const [createTraslado] = useCreateTrasladoMutation();
  const [updateTraslado] = useUpdateTrasladoMutation();

  const { data: sucursales = [], isLoading: isLoadingSucursal } =
    useGetSucursalBusquedaQuery("");

  const { data: productos = [], isLoading: isLoadingProductos } =
    useGetProductosTrasladoQuery(id, {
      skip: !id,
    });

  const esSolicitante = isEditPage
    ? trasladoEdit?.sucursalOrigenID === sucursalID
    : true;

  const selectFieldEstado = getSelectEstado(
    trasladoEdit?.estado || "SOLICITADO",
    isEditPage,
    esSolicitante
  );

  const initialValues = useMemo(() => {
    if (!trasladoEdit || isLoading || isLoadingProductos) return initialForm;

    return {
      ...initialForm,
      sucursalOrigenID: trasladoEdit.sucursalOrigenID,
      sucursalDestinoID: trasladoEdit.sucursalDestinoID,
      estado: trasladoEdit.estado,
      usuarioID: trasladoEdit.usuarioID,
      fechaSolicitud: trasladoEdit.fechaSolicitud.split("T")[0],
      fechaEnvio: trasladoEdit.fechaEnvio,
      fechaRecepcion:
        trasladoEdit.fechaRecepcion ?? new Date().toISOString().split("T")[0],
      detalles: productos.map((p) => ({
        nombre: p.nombreProducto,
        cantidad: `${p.cantidad}`,
      })),
    };
  }, [trasladoEdit, isLoading, productos, isLoadingProductos]);

  const onSubmit = async (form) => {
    try {
      setIsLoadingAction(true);

      if (isEditPage) {
        let traslado = {
          estado: form.estado,
          sucursalID,
        };

        if (esSolicitante) {
          (traslado.fechaRecepcion = new Date(
            `${form.fechaRecepcion}T00:00:00`
          ).toISOString()),
            (traslado.estado = "RECIBIDO");
        } else {
          traslado.fechaEnvio = form.fechaEnvio;
        }

        await updateTraslado({ id, ...traslado }).unwrap();
        refetch();

        console.log(JSON.stringify(traslado));
      } else {
        let detalles = form.detalles.map((d) => ({
          cantidad: d.valor,
          productoID: d.elementoID,
        }));

        let traslado = {
          fechaSolicitud: new Date().toISOString(),
          fechaEnvio: form.fechaEnvio ?? null,
          fechaRecepcion: form.fechaRecepcion ?? null,
          sucursalOrigenID: sucursalID,
          sucursalDestinoID: form.sucursalDestinoID,
          usuarioID: user.usuarioID,
          detalles,
        };

        await createTraslado(traslado).unwrap();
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
    if (isLoading || !trasladoEdit) return <Loader />;
  } else {
    if (isLoadingSerie || isLoadingSucursal) return <Loader />;
  }

  return (
    <>
      <FormDeTraslado
        initialForm={initialValues}
        validateForm={validateForm}
        onSubmit={onSubmit}
        isEditPage={isEditPage}
        user={user}
        selectFieldEstado={selectFieldEstado[0]}
        serie={trasladoEdit ? trasladoEdit.serie : serie}
        sucursales={sucursales
          .filter((s) => s.sucursalID !== sucursalID)
          .map((s) => ({
            label: s.nombre,
            order: s.sucursalID,
          }))}
        esSolicitante={esSolicitante}
        formTableHeader={formTableHeader}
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

export default TrasladoForm;
