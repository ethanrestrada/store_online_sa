export const maintenanceEntities = ["productos", "promociones", "marcas", "clientes", "usuarios", "sucursales", "categorias"];
export function canMaintain(entity, session) {
  return Boolean(session && maintenanceEntities.includes(entity) &&
    (!["usuarios", "sucursales"].includes(entity) || session.isAdministrator));
}
export function passwordError(password, isEdit) {
  const value = String(password ?? "").trim();
  if (!value && isEdit) return "";
  return value.length < 6 ? "La contraseña debe tener al menos 6 caracteres." : "";
}
export function requirePassword(password, isEdit) {
  const error = passwordError(password, isEdit);
  if (error) throw new Error(error);
  return String(password ?? "").trim();
}
export const defaultEmployeeImage = "https://nwsuezrjwffiuaftiwhj.supabase.co/storage/v1/object/public/iamges/usuarios/user.svg";
export async function employeePayload(form, existing, branchId, upload) {
  const contrasena = requirePassword(form.contrasena, Boolean(existing));
  let imagenUrl = form.imageRemoved ? defaultEmployeeImage : (existing?.imagenUrl || defaultEmployeeImage);
  if (typeof File !== "undefined" && form.imagen instanceof File) imagenUrl = await upload(form.imagen, "iamges", "usuarios");
  return { nombre: form.nombre, nombreUsuario: form.nombreUsuario, email: form.email,
    rolID: Number(form.rolID), contrasena, imagenUrl, ...(!existing ? { sucursalID: branchId } : {}) };
}
export function promotionPayload(form) {
  const ids = form.detalles.map(d => Number(d.elementoID));
  if (ids.length > 100 || ids.some(id => !Number.isSafeInteger(id) || id <= 0) || new Set(ids).size !== ids.length)
    throw new Error("Indique hasta 100 productos sin repetir.");
  return { nombre: form.nombre, tipoDescuento: form.tipoDescuento, valorDescuento: Number(form.valorDescuento),
    fechaInicio: `${form.fechaInicio}T00:00:00Z`, fechaFin: `${form.fechaFin}T23:59:59Z`, productos: ids.map(productoID => ({ productoID })) };
}
