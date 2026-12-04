import { useGetMarcasQuery } from "../api/marcasApi";
import Loader from "../components/Loader";
import "./Marcas.css";

function Marcas() {
  const { currentData: marcas, isFetching, isError, refetch } = useGetMarcasQuery();

  if (isFetching) return <Loader />;
  if (isError || !marcas) return <div role="alert"><p>No se pudieron cargar las marcas.</p><button onClick={refetch}>Reintentar</button></div>;

  return (
    <div className="marcas-container">
      <div className="marcas-title">
        <h1>Marcas asociadas</h1>
      </div>
      <div className="marcas-cards">
        {marcas.length === 0 && <p role="status">No hay marcas disponibles.</p>}
        {marcas.map((m) => (
          <div className="marca-card" key={m.marcaID}>
            <figure>
              <img src={m.imagenUrl} alt={m.nombre} />
              <figcaption>{m.nombre}</figcaption>
            </figure>
          </div>
        ))}
      </div>
    </div>
  );
}

export default Marcas;
