import { useParams } from "react-router-dom";
import { useGetMarcaByIdQuery } from "../../api/marcasApi";
import Loader from "../../components/Loader";
import ObjectInfo from "../../components/collection/ObjectInfo";

function MarcaInfo() {
  const { id } = useParams();

  const { data: marca = {}, isLoading } = useGetMarcaByIdQuery(id, {
    skip: !id,
  });

  if (isLoading) return <Loader />;

  const mainFields = [[{ label: "Nombre", value: marca.nombre }]];

  return (
    <ObjectInfo
      title={marca.nombre}
      fields={mainFields}
      imagen={marca.imagenUrl}
    />
  );
}

export default MarcaInfo;
