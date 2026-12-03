import { useGetMarcasQuery } from "../api/marcasApi";
import Loader from "../components/Loader";
import "./Marcas.css";

function Marcas() {
  const { data: marcas, isLoading } = useGetMarcasQuery();

  if (isLoading) return <Loader />;

  return (
    <div className="marcas-container">
      <div className="marcas-title">
        <h1>Marcas asociadas</h1>
      </div>
      <div className="marcas-cards">
        {marcas.map((m, index) => (
          <div className="marca-card" key={index}>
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
