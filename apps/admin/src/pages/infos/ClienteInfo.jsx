import { useParams } from "react-router-dom";
import Loader from "../../components/Loader";
import ObjectInfo from "../../components/collection/ObjectInfo";
import { useGetClienteByIdQuery } from "../../api/clientesApi";
import { formatearFecha } from "../../utils/logUtil";

function ClienteInfo() {
  const { id } = useParams();

  const { data: cliente = {}, isLoading } = useGetClienteByIdQuery(id, {
    skip: !id,
  });

  if (isLoading) return <Loader />;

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
