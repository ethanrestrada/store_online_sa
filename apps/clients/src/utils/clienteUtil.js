export const initialFormCreate = {
  nombre: "",
  email: "",
  telefono: "",
  direccion: "",
  contrasena: "",
  nombreUsuario: "",
};

export const initialFormLogin = {
  nombreUsuario: "",
  contrasena: "",
};

export const validateFormCreate = (form) => {
  let errors = {};

  // Nombre
  if (!form.nombre.trim()) {
    errors.nombre = "El nombre es obligatorio";
  }

  // Email
  if (!form.email.trim()) {
    errors.email = "El correo electrónico es obligatorio";
  } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) {
    errors.email = "Debe ingresar un correo electrónico válido";
  }

  // Teléfono
  if (!form.telefono.trim()) {
    errors.telefono = "El teléfono es obligatorio";
  } else if (!/^\d{8,15}$/.test(form.telefono)) {
    errors.telefono = "El teléfono debe tener entre 8 y 15 dígitos numéricos";
  }

  // Dirección
  if (!form.direccion.trim()) {
    errors.direccion = "La dirección es obligatoria";
  }

  // Nombre de usuario
  if (!form.nombreUsuario.trim()) {
    errors.nombreUsuario = "El nombre de usuario es obligatorio";
  }

  if (!form.contrasena.trim() || form.contrasena.length < 6) {
    errors.contrasena = !form.contrasena.trim()
      ? "La contraseña es obligatoria."
      : "La nueva contraseña no puede ser menor a 6 dígitos.";
  }

  return errors;
};

export const validateFormLogin = (form) => {
  let errors = {};

  // Nombre de usuario
  if (!form.nombreUsuario.trim()) {
    errors.nombreUsuario = "El nombre de usuario es obligatorio";
  }

  if (!form.contrasena.trim()) {
    errors.contrasena = "La contraseña es obligatoria.";
  }

  return errors;
};
