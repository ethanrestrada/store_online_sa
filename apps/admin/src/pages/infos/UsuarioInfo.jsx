import QueryError from "../../components/QueryError";
import { useParams } from "react-router-dom";
import Loader from "../../components/Loader";
import ObjectInfo from "../../components/collection/ObjectInfo";
import { useGetUsuarioByIdQuery } from "../../api/usuariosApi";

function UsuarioInfo() {
  const { id } = useParams();

  const { currentData: usuario, isFetching, isError, error, refetch } = useGetUsuarioByIdQuery(id, {
    skip: !id,
    refetchOnMountOrArgChange: true,
  });

  if (isFetching) return <Loader />;
  if (isError || !usuario) return <QueryError error={error} retry={id ? refetch : undefined} />;

  const mainFields = [
    [
      { label: "Rol del sistema", value: usuario.rol?.nombre ?? "Sin rol" },
      {
        label: "Nombre de usuario",
        value: usuario.nombreUsuario,
      },
    ],
    [{ label: "Email", value: usuario.email }],
  ];

  return (
    <ObjectInfo
      title={usuario.nombre}
      fields={mainFields}
      imagen={usuario.imagenUrl}
    />
  );
}

export default UsuarioInfo;
