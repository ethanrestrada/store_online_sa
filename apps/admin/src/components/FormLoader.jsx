import Loader from "./Loader";

function FormLoader() {
  return (
    <div
      style={{
        width: "90%",
        // minHeight: "100vh",
        // margin: "0 auto",
        position: "fixed",
        // background: "rgba(0, 0, 0, 0.5)",
      }}
    >
      <div
        style={{
          width: "100%",
          height: "100vh",
          display: "flex",
          justifyContent: "center",
          alignItems: "center",
        }}
      >
        <Loader />
      </div>
    </div>
  );
}

export default FormLoader;
