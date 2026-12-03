import { Link, useNavigate } from "react-router-dom";
import useForm from "../../hooks/useForm";
import { initialFormCreate, validateFormCreate } from "../../utils/clienteUtil";
import FormControl from "../form/FormControl";
import "./CreateAccount.css";
import { clientesApi, useCreateClienteMutation } from "../../api/clientesApi";
import { useDispatch } from "react-redux";
import { useState } from "react";
import Loader from "../Loader";

function CreateAccount() {
  const navigate = useNavigate();
  const dispatch = useDispatch();
  const [submitError, setSubmitError] = useState("");
  const [createCliente, { isLoading }] = useCreateClienteMutation();

  const onSubmit = async (formData) => {
    try {
      setSubmitError("");
      const result = await createCliente(formData).unwrap();
      localStorage.setItem("token", result.token);
      localStorage.setItem("user", JSON.stringify(result.usuario));
      dispatch(clientesApi.util.resetApiState());
      navigate("/account-info", { replace: true });
    } catch {
      setSubmitError("No se pudo crear la cuenta. Revisa los datos e intenta nuevamente.");
    }
  };

  const { form, errors, handleChange, handleSubmit } = useForm(
    initialFormCreate,
    validateFormCreate,
    onSubmit
  );

  return (
    <div className="create-container">
      <form onSubmit={handleSubmit}>
        <h2>Información requerida</h2>
        <div className="create-controls">
          <div className="form-row">
            <FormControl
              label="Ingrese su nombre"
              iconName="user"
              type="text"
              placeholder="Nombre completo"
              name="nombre"
              onChange={handleChange}
              value={form.nombre}
              errorMessage={errors.nombre}
            />
            <FormControl
              label="Correo electrónico"
              iconName="email"
              type="email"
              placeholder="Email"
              name="email"
              value={form.email}
              onChange={handleChange}
              errorMessage={errors.email}
            />
          </div>
          <div className="form-row">
            <FormControl
              label="Teléfono"
              iconName="phone"
              type="tel"
              placeholder="Nombre completo"
              name="telefono"
              onChange={handleChange}
              value={form.telefono}
              errorMessage={errors.telefono}
            />
            <FormControl
              label="Dirección"
              iconName="location"
              type="text"
              placeholder="Dirección"
              name="direccion"
              value={form.direccion}
              onChange={handleChange}
              errorMessage={errors.direccion}
            />
          </div>
          <div className="form-row">
            <FormControl
              label="Ingrese su nombre de usuario"
              iconName="username"
              type="text"
              placeholder="Nombre de usuario"
              name="nombreUsuario"
              onChange={handleChange}
              value={form.nombreUsuario}
              errorMessage={errors.nombreUsuario}
            />
            <FormControl
              label="Ingrese su contraseña"
              iconName="lock"
              type="password"
              placeholder="Contraseña"
              name="contrasena"
              value={form.contrasena}
              onChange={handleChange}
              errorMessage={errors.contrasena}
            />
          </div>
        </div>
        {submitError && <p role="alert">{submitError}</p>}
        <button type="submit" disabled={isLoading}>Crear cuenta</button>
        <Link to="/login">Iniciar sesión</Link>
        {isLoading && <Loader />}
      </form>
    </div>
  );
}

export default CreateAccount;
