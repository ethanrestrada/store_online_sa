import QueryError from "../../components/QueryError";
import { useParams } from "react-router-dom";
import { useGetMarcaByIdQuery } from "../../api/marcasApi";
import Loader from "../../components/Loader";
import ObjectInfo from "../../components/collection/ObjectInfo";

function MarcaInfo() {
  const { id } = useParams();

  const { currentData: marca, isFetching, isError, error, refetch } = useGetMarcaByIdQuery(id, {
    skip: !id,
    refetchOnMountOrArgChange: true,
  });

  if (isFetching) return <Loader />;
  if (isError || !marca) return <QueryError error={error} retry={id ? refetch : undefined} />;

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
