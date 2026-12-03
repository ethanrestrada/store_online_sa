import { useParams } from "react-router-dom";
import Loader from "../../components/Loader";
import ObjectInfo from "../../components/collection/ObjectInfo";
import { useGetUsuarioByIdQuery } from "../../api/usuariosApi";

function UsuarioInfo() {
  const { id } = useParams();

  const { data: usuario = {}, isLoading } = useGetUsuarioByIdQuery(id, {
    skip: !id,
  });

  if (isLoading) return <Loader />;

  const mainFields = [
    [
      { label: "Rol del sistema", value: usuario.rol.nombre },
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
