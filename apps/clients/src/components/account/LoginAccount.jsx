import { Link, Navigate, useNavigate } from "react-router-dom";
import useForm from "../../hooks/useForm";
import { initialFormLogin, validateFormLogin } from "../../utils/clienteUtil";
import FormControl from "../form/FormControl";
import "./LoginAccount.css";
import { useLoginMutation } from "../../api/loginApi";
import Loader from "../Loader";
import { useState } from "react";
import { useDispatch } from "react-redux";
import { getCustomerId } from "@store/auth";
import { clientesApi } from "../../api/clientesApi";

function LoginAccount() {
  const [login, { isLoading }] = useLoginMutation();
  const navigate = useNavigate();
  const dispatch = useDispatch();
  const [submitError, setSubmitError] = useState("");

  const onSubmit = async (formData) => {
    try {
      setSubmitError("");
      const data = await login(formData).unwrap();
      localStorage.setItem("token", data.token);
      localStorage.setItem("user", JSON.stringify(data.usuario));
      dispatch(clientesApi.util.resetApiState());
      navigate("/account-info", { replace: true });
    } catch {
      setSubmitError("No se pudo iniciar sesión. Revisa tus credenciales e intenta nuevamente.");
    }
  };

  const { form, errors, handleChange, handleSubmit } = useForm(
    initialFormLogin,
    validateFormLogin,
    onSubmit
  );

  if (getCustomerId()) return <Navigate to="/account-info" replace />;

  return (
    <div className="login-container">
      <form onSubmit={handleSubmit}>
        <h2>Iniciar Sesión</h2>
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
        {submitError && <p role="alert">{submitError}</p>}
        <button type="submit" disabled={isLoading}>Iniciar sesión</button>
        <Link to="/signin">Registrarse</Link>
        {isLoading && <Loader />}
      </form>
    </div>
  );
}

export default LoginAccount;
