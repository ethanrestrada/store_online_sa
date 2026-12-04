export default function QueryError({ message = "No se pudieron consultar los datos.", error, retry }) {
  return <div role="alert"><p>{error?.status === 404 ? "No se encontró el registro solicitado." : message}</p>
    {retry && <button type="button" onClick={retry}>Reintentar</button>}
  </div>;
}
