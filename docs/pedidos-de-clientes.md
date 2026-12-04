# Consultas de tienda y pedidos de clientes

Implementación del 4 de diciembre de 2026 para P02.

## Consultas públicas

Las rutas administrativas de sucursales, inventarios y búsqueda de cotización
siguen siendo privadas. La tienda utiliza estos contratos independientes:

| Método y ruta bajo `/api` | Resultado |
| --- | --- |
| GET `/tienda/sucursales` | ID y nombre de sucursales activas. |
| GET `/tienda/productos/{id}/disponibilidad` | Sucursales activas con inventario activo, producto activo y stock positivo. Devuelve `sucursalID`, `sucursalNombre` y `stock`. |
| POST `/tienda/sucursales/{id}/disponibilidad` | Consulta de solo lectura de hasta 100 IDs de productos. Devuelve ID, stock disponible y precio vigente calculado en servidor. Productos inexistentes/inactivos tienen stock y precio cero. |
| GET `/tienda/productos?sucursalId=1&busqueda=texto` | Hasta 50 productos activos para la consulta de cotización, con precio original, promoción vigente y stock en la sucursal activa. La búsqueda admite hasta 100 caracteres. |

No se exponen entidades completas, costos, empleados ni movimientos de inventario.
El stock consultado es informativo; no constituye una reserva.

## Pedido del cliente

`POST /pedidos` requiere un token de cliente. El contrato contiene únicamente:

```json
{
  "solicitudID": "4aa28c53-c029-4ceb-9822-650c07fdd160",
  "sucursalID": 1,
  "detalles": [{ "productoID": 1, "cantidad": 2 }]
}
```

El propietario se obtiene del token. El servidor valida cliente/sucursal/productos
activos, cantidades positivas, productos sin repetir, hasta 100 líneas y stock
suficiente al recibir el pedido. Calcula promociones, precios y total estimado.
La operación persiste el pedido y sus detalles dentro de una transacción serializable.
No crea ventas, reservas, pagos ni movimientos de stock.

La clave `solicitudID` es única por cliente. Repetir la clave con las mismas
sucursales/productos/cantidades devuelve el pedido existente; reutilizarla con
otro contenido devuelve 409. El navegador conserva la clave ante un fallo de
red para poder reintentar sin duplicar el pedido. Se elimina después de recibir
una confirmación. Cada cuenta conserva su propia clave de solicitud.

| Ruta | Autorización y comportamiento |
| --- | --- |
| GET `/pedidos?pageNumber=1&pageSize=10&estado=PENDIENTE` | El cliente ve solo sus pedidos; el gerente ve los de su sucursal; el administrador ve todas las sucursales. Estado es opcional; la paginación es obligatoriamente válida. |
| GET `/pedidos/{id}` | Mismo alcance de propietario/sucursal. Incluye detalles, total estimado y venta asociada si existe. |
| POST `/pedidos/{id}/anular` | Propietario o empleado autorizado. PENDIENTE pasa a ANULADO; repetir ANULADO no altera nada. Un pedido convertido debe gestionarse desde su venta. |
| POST `/pedidos/{id}/convertir` | Solo empleados con acceso a la sucursal. PENDIENTE pasa a CONVERTIDO y crea una única venta PENDIENTE. Repetir la conversión devuelve el mismo pedido y venta. |

La conversión vuelve a revisar disponibilidad y precios vigentes. El total del
pedido conserva su estimación original; la venta contiene los precios revisados.
El empleado autor se toma del token. Pedido, venta, líneas y log se guardan en
la misma transacción; un fallo revierte todos esos cambios. La conversión no
descuenta stock: ese movimiento ocurre con el pago administrativo de la venta.
Los clientes no pueden utilizar `POST /ventas` ni convertir pedidos.

La tienda permite enviar desde el carrito y consultar/anular en `/mis-pedidos`.
El panel ofrece `/pedidos`, filtros por estado y enlace a la venta creada.
Login, cambio de cuenta y salida limpian las cachés privadas de pedidos.
P05 integra `/Carritos/actual` y las cotizaciones. La tienda envía ahora mediante
`POST /pedidos/desde-carrito`, con vaciado atómico y control de cantidades esperadas.
Redux/localStorage se reserva al invitado. Véase la [integración P05](h35-carritos-y-cotizaciones.md#integración-p05--4-de-diciembre-de-2026).

## Migración y validación

La migración `20261204063352_CustomerOrders` agrega `pedido` y `detalle_pedido`,
relaciones, validaciones e índices únicos. Está generada y probada sobre un
PostgreSQL temporal. El 4 de diciembre de 2026 se aplicó también a la base local
`localhost:5432/store_online`, después de respaldar y reconciliar el esquema
existente mediante [baseline](../backend/Data/README.md#baseline-de-la-base-local-existente).
No se aplicó a Supabase ni a otros entornos.

Para un entorno con historial de migraciones ya establecido:

```powershell
# Desde backend, con la configuración del entorno de destino revisada:
dotnet ef migrations script --idempotent --project Data --startup-project API
dotnet ef database update --project Data --startup-project API
```

Para esquemas existentes sin historial, seguir primero el procedimiento de
[configuración y baseline](../backend/Data/README.md). No ejecutar InitialCreate
sobre tablas existentes. La publicación requiere aplicar la migración de pedidos
al entorno correspondiente antes de utilizar las pantallas nuevas.

Se aprobaron 67 pruebas de backend y 36 de frontend. Se verifican consultas
públicas con anónimo/cliente, aislamiento de cuentas/sucursales, precios de
servidor, reintentos, conversión concurrente, pago posterior y rollback real.
Las pruebas de renderizado cubren carrito sin sucursal, precios públicos y
stock insuficiente. Ambas aplicaciones compilan; lint conserva únicamente una
advertencia previa de hooks en `InputRange` y Vite avisa del tamaño de bundles.

El recorrido interactivo de compra no quedó validado: el navegador integrado
agotó el tiempo de conexión local y el control del navegador instalado se detuvo
al no poder verificar su URL con suficiente confianza. Ese recorrido sigue pendiente.

## Búsqueda del listado administrativo

El listado admite búsqueda por número de pedido o parte del nombre del cliente,
estado, fechas desde/hasta inclusivas en UTC y sucursal para administradores.
`GET /api/pedidos` recibe `busqueda`, `fechaDesde`, `fechaHasta` (`YYYY-MM-DD`) y
`sucursalId`, además de `estado`, `pageNumber` y `pageSize`. Los filtros se aplican
antes de contar y paginar. Los gerentes solo consultan su sucursal y los clientes
solo sus propios pedidos, aunque envíen filtros manualmente. No requiere migración.

