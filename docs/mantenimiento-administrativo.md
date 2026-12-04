# Mantenimiento administrativo (P06)

Implementado el 4 de diciembre de 2026. No requiere migración de base de datos.

## Guardados conjuntos

`PUT /api/productos/{id}` admite `inventario: { sucursalID, stock }` opcional.
Metadatos e inventario se guardan en la misma transacción. Omitir `inventario`
conserva el contrato de edición de metadatos. El servidor valida stock entero no
negativo y acceso a la sucursal; un gerente solo cambia stock de su sucursal.
El alta conserva su contrato existente de producto con inventarios.

`PUT /api/promociones/{id}` admite `productos: [{ productoID }]` opcional.
Omitirlo o enviar null conserva asociaciones; enviar una lista vacía las desactiva
todas. Una lista reemplaza el conjunto activo, con hasta 100 IDs positivos sin
repetir. Las relaciones anteriores se reactivan sin duplicación. Metadatos y
asociaciones se revierten juntos si cualquier escritura falla. El alta requiere
al menos un producto. FIJO representa un importe de descuento, no el precio final.

La interfaz envía una solicitud por guardado y espera `.unwrap()` antes de mostrar
éxito. Los fallos conservan el formulario y se bloquean controles mientras guarda.

## Contraseñas e imágenes

Crear usuario/cliente o cambiar su contraseña exige seis caracteres como mínimo,
tras quitar espacios exteriores. Una contraseña vacía al editar conserva la actual.
La regla se valida en ambas capas; las contraseñas existentes siguen funcionando.

Editar usuario sin seleccionar archivo conserva la URL existente. Eliminar su
imagen selecciona la imagen predeterminada. Una nueva imagen se sube dentro del
manejo de errores, después de validar la contraseña y antes de escribir el usuario.
Un error de subida impide guardar. Supabase y PostgreSQL no comparten transacción:
si la subida termina y falla la escritura, el archivo puede quedar sin referencia.

## Pantallas, estado y permisos

Productos, promociones, marcas, clientes y categorías permiten mantenimiento a
administrador y gerente. Usuarios y sucursales se reservan al administrador.
Las políticas del servidor siguen siendo la autoridad para todas las solicitudes.

Los listados incluyen activar/desactivar, consultan nuevamente el estado guardado
y permiten reintentar errores. Si el PATCH termina pero la consulta falla, se indica
que el estado se guardó y que falta actualizar la lista. Desactivar modifica la
entidad seleccionada; no introduce bajas en cascada de entidades relacionadas.

Categorías tiene rutas `/categorias`, `/categorias/new`, `/categorias/:id` y
`/categorias/:id/edit`. Su consulta privada usa `GET /api/categorias/administracion`
y `GET /api/categorias/administracion/{id}`. El listado admite filtro
activo/inactivo/todos, búsqueda y paginación. Las escrituras conservan el contrato
previo de nombre como cadena JSON. La consulta pública de categorías se conserva.

Sucursales ofrece las mismas rutas bajo `/sucursales`. El formulario administra
nombre, dirección, teléfono, email y URL opcional de imagen. El inventario de la
sucursal se modifica desde producto, con el contrato conjunto anterior.

## Verificación y límites

79 pruebas de backend y 57 de frontend aprobadas. Las pruebas de mantenimiento
comprueban transacciones con PostgreSQL temporal, permisos y estado, contraseñas,
conservación de foto, fallo simulado de subida y contratos/renderizado frontend.
Administración compila y lint no presenta errores. Permanece una advertencia
previa de hooks en InputRange y la advertencia de tamaño del bundle de Vite.

Pendientes de verificación: recorrido interactivo en navegador de crear, editar,
recargar y activar/desactivar con ambos roles; subida real contra Supabase.
Las pruebas no usan la base de desarrollo ni certifican el servicio externo.
