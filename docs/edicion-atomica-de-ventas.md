# Edición de ventas en una sola operación

Actualización de P04 del 4 de diciembre de 2026.

## Contrato de consulta

`GET /api/ventas/{id}` sigue reservado a empleados con acceso a la sucursal de la
venta. Ahora devuelve también `ventaID`, `sucursalID`, `total` y los `detalles`
activos, además de serie, fecha, estado, cliente y empleado. Cada detalle incluye
su identificador, producto/nombre, cantidad, precios guardados y subtotal.

El formulario utiliza esta respuesta para cargar el documento completo. La
sucursal pertenece a la venta, aunque el administrador esté asignado a otra.
La vista `/ventas/:id` presenta el documento sin controles de modificación.

## Actualización conjunta

`PUT /api/ventas/{id}` acepta una lista opcional de productos y cantidades:

```json
{
  "estado": "PAGADO",
  "detalles": [
    { "productoID": 1, "cantidad": 3 },
    { "productoID": 2, "cantidad": 1 }
  ]
}
```

La lista representa todos los detalles activos que deben quedar guardados.
Actualiza cantidades existentes, agrega nuevos productos y desactiva los que
se omiten. Si se vuelve a incluir un producto desactivado, se reutiliza su línea.
Se validan entre 1 y 100 productos distintos con cantidades enteras positivas.
Una lista vacía es inválida; omitir `detalles` o enviarlo como `null` conserva
el contrato anterior de cambio de estado sin modificar líneas.

Solo se modifican líneas de ventas pendientes. Precios, promociones, subtotales
y total se calculan en el servidor; los importes, empleado, serie o sucursal
enviados por el navegador no sustituyen los datos persistidos de la venta.

El reemplazo de detalles, recálculo, cambio de estado, movimientos de stock y
logs comparten una transacción serializable. Si el pago falla por stock insuficiente,
o falla el guardado final, se revierten todos esos cambios. Los endpoints anteriores
de detalles siguen disponibles; el formulario ya no encadena sus mutaciones.

## Estados, cancelación y reintentos

| Estado guardado | Acciones de la interfaz |
| --- | --- |
| PENDIENTE | Modificar productos/cantidades y guardar pendiente o pagada; cancelar. |
| PAGADO | Consultar líneas de solo lectura; cancelar con devolución de stock. |
| CANCELADO | Consultar sin reabrir, pagar ni editar productos. |

Al escoger cancelar, el formulario muestra los detalles registrados y envía
solo `estado = CANCELADO`. Los cambios locales de productos no se aplican.
Esto permite cancelar incluso si un producto dejó de estar activo. Cancelar una
venta pagada devuelve las cantidades registradas una sola vez; cancelar una
pendiente no mueve stock. Las ventas canceladas no se reabren.

Repetir un pago con el mismo estado y los mismos productos/cantidades devuelve
éxito sin recalcular ni descontar stock nuevamente. Intentar modificar las líneas
de una venta ya pagada o cancelada devuelve conflicto. Repetir una cancelación
no duplica la devolución. Ante un fallo de red sin confirmación, debe consultarse
el documento antes de asumir que el guardado no ocurrió.

Los totales mostrados al editar son una previsión con los precios cargados; al
guardar se aplican las promociones vigentes. Los precios finales de cero se
conservan correctamente en la interfaz. Tras un guardado confirmado se actualizan
las consultas de ventas y se descartan cachés de inventario y productos.

## Validación y alcance

Se aprobaron 44 pruebas de frontend y 71 de backend, sin fallos ni omisiones.
Administración compila y lint no presenta errores; conserva una advertencia
previa de hooks en InputRange y el aviso de tamaño de bundle de Vite.

Las pruebas HTTP con PostgreSQL temporal verifican persistencia al volver a
consultar, altas/bajas/reactivación, precios de servidor, permisos por sucursal,
pago concurrente, reintentos, devolución de stock y rollback de líneas/totales/logs.
Las pruebas de frontend cubren el payload completo, estados, validaciones y
renderizado de cantidades, cancelación, vista de solo lectura y precios de cero.

Esta actualización no necesita migraciones ni escribe en la base de desarrollo.
El recorrido interactivo en navegador sigue pendiente; la evidencia automatizada
no sustituye la comprobación visual de editar, guardar y recargar.
