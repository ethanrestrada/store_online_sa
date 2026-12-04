import QueryError from "../../components/QueryError";
import { useParams } from "react-router-dom";
import Loader from "../../components/Loader";
import ObjectInfo from "../../components/collection/ObjectInfo";
import { useGetClienteByIdQuery } from "../../api/clientesApi";
import { formatearFecha } from "../../utils/logUtil";

function ClienteInfo() {
  const { id } = useParams();

  const { currentData: cliente, isFetching, isError, error, refetch } = useGetClienteByIdQuery(id, {
    skip: !id,
    refetchOnMountOrArgChange: true,
  });

  if (isFetching) return <Loader />;
  if (isError || !cliente) return <QueryError error={error} retry={id ? refetch : undefined} />;

  const mainFields = [
    [
      {
        label: "Fecha de registro",
        value: formatearFecha(cliente.fechaRegistro),
      },
      {
        label: "Teléfono",
        value: cliente.telefono,
      },
    ],
    [{ label: "Email", value: cliente.email }],
    [{ label: "Dirección de residencia", value: cliente.direccion }],
  ];

  return (
    <ObjectInfo
      title={cliente.nombre}
      fields={mainFields}
      imagen="https://nwsuezrjwffiuaftiwhj.supabase.co/storage/v1/object/public/iamges/usuarios/user.svg"
    />
  );
}

export default ClienteInfo;
