import useForm from "../hooks/useForm";
import FormControl from "./form/FormControl";
import "./LoginForm.css";

const initialForm = {
  NombreUsuario: "",
  Contrasena: "",
};

const validateForm = (form) => {
  let errors = {};
  if (!form.NombreUsuario.trim()) {
    errors.NombreUsuario = "El nombre de usuario es obligatorio";
  }
  if (!form.Contrasena.trim()) {
    errors.Contrasena = "La contraseña es obligatoria";
  }
  return errors;
};

function LoginForm({ login }) {
  const onSubmit = (formData) => {
    login(formData);
  };

  const { form, errors, handleChange, handleSubmit } = useForm(
    initialForm,
    validateForm,
    onSubmit
  );

  return (
    <form onSubmit={handleSubmit} className="login-form">
      <h2>Iniciar Sesión</h2>
      <FormControl
        iconName="user"
        label="Ingrese su nombre de usuario"
        type="text"
        placeholder="Nombre de usuario"
        name="NombreUsuario"
        value={form.NombreUsuario}
        onChange={handleChange}
        errorMessage={errors.NombreUsuario}
      />
      <FormControl
        label="Ingrese su contraseña"
        iconName="lock"
        type="password"
        placeholder="Contraseña"
        name="Contrasena"
        value={form.Contrasena}
        onChange={handleChange}
        errorMessage={errors.Contrasena}
      />
      <button type="submit">Acceder</button>
    </form>
  );
}

export default LoginForm;
