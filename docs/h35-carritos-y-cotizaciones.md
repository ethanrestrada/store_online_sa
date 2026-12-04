# H35: carritos y cotizaciones

Implementado el 3 de diciembre de 2026. Se utilizan las entidades y tablas existentes,
sin agregar migraciones ni modificar el esquema o la base configurada del usuario.

## Arquitectura y permisos

API expone rutas y políticas; Business valida identidad, productos, precios y
transiciones; Data materializa consultas y persiste dentro de la unidad transaccional
existente. Common contiene los DTO. Business no depende de EF, Npgsql o Supabase.

Todas las rutas requieren un JWT de cuenta activa. El carrito corresponde únicamente
al cliente autenticado; no recibe un ClienteID para seleccionar otro propietario.
Un empleado no accede a carritos. Las cotizaciones pertenecen a un cliente y una
sucursal: el cliente opera solo las suyas, el empleado solo las de su sucursal y el
administrador puede operar entre sucursales. Los cambios realizados por empleados
registran su identidad en el log; no se guarda un ClienteID como UsuarioID del log.

## Carrito

| Método | Ruta | Cuerpo / resultado |
| --- | --- | --- |
| GET | `/api/Carritos/actual` | Carrito y detalles; si no existe, devuelve uno vacío con CarritoID null, sin insertarlo. |
| PUT | `/api/Carritos/actual` | Reemplaza todos los detalles; un arreglo vacío lo vacía. |
| POST | `/api/Carritos/actual/importar` | Incorpora detalles de invitado sin quitar productos remotos y conserva la mayor cantidad de cada producto. Repetir el mismo contenido no suma cantidades. |
| PUT | `/api/Carritos/actual/productos/{productoId}` | `{ "cantidad": 2 }`: fija la cantidad absoluta, sin sumarla. |
| DELETE | `/api/Carritos/actual/productos/{productoId}` | Retira el producto; devuelve 204 aunque ya no esté. |
| DELETE | `/api/Carritos/actual` | Vacía el carrito; devuelve 204 aunque ya esté vacío o no exista. |

Ejemplo de reemplazo:

```json
{
  "detalles": [
    { "productoID": 1, "cantidad": 2 },
    { "productoID": 2, "cantidad": 1 }
  ]
}
```

Se permiten hasta 100 productos distintos, con IDs y cantidades positivos. Productos
desconocidos generan 404 y productos inactivos 409. Los campos de importes y propietario
ajenos al contrato no determinan los valores persistidos. El servidor calcula precios,
promociones vigentes UTC, subtotales y total. GET vuelve a calcular los importes actuales
para los productos activos; no modifica por ello la copia persistida. Un producto
inactivo conserva su último importe almacenado y aparece con ProductoActivo false,
para permitir retirarlo o vaciar el carrito. Agregar o cambiar cantidades requiere
que todos los productos resultantes estén activos.

El carrito se crea al guardar su primer contenido. Las escrituras serializables y los
reintentos completos evitan crear dos carritos por cliente mediante estas rutas o
perder actualizaciones concurrentes. No se añadió un índice único: se presupone que
los datos anteriores no contienen carritos duplicados por cliente; no se fusionan
ni eliminan automáticamente datos preexistentes.

## Cotizaciones

El listado administrativo permite combinar búsqueda por número (por ejemplo `#12`)
o parte del nombre del cliente, estado y fechas desde/hasta inclusivas en UTC. El
administrador también puede elegir sucursal; el gerente permanece restringido a
su sucursal. Se aplican los filtros en el servidor antes del conteo y la paginación.
La API recibe `busqueda`, `fechaDesde` y `fechaHasta` (`YYYY-MM-DD`), además de sus
filtros anteriores. La búsqueda admite hasta 100 caracteres y rechaza rangos invertidos.
Estas consultas no requieren migraciones.

| Método | Ruta | Acción |
| --- | --- | --- |
| POST | `/api/Cotizaciones` | Crea un BORRADOR y devuelve 201, documento y Location. |
| POST | `/api/Cotizaciones/desde-carrito` | Solo cliente: copia cantidades de su carrito y calcula precios para la sucursal indicada. |
| GET | `/api/Cotizaciones/{id}` | Devuelve cabecera y detalles autorizados. |
| GET | `/api/Cotizaciones` | Lista paginada de cabeceras; filtros opcionales clienteId, sucursalId y estado. |
| PUT | `/api/Cotizaciones/{id}` | Reemplaza detalles únicamente en BORRADOR. |
| PATCH | `/api/Cotizaciones/{id}/estado` | Aplica una transición de estado. |

Alta directa por un cliente (ClienteID se obtiene de su token):

```json
{
  "sucursalID": 1,
  "detalles": [{ "productoID": 1, "cantidad": 2 }]
}
```

Un empleado debe incluir `clienteID` de un cliente activo y seleccionar una sucursal
autorizada. Un cliente que indique otro ClienteID recibe 403. Cliente y sucursal
permanecen fijos después del alta. PUT recibe solamente el objeto con `detalles`.

Desde carrito:

```json
{ "sucursalID": 1 }
```

Un carrito vacío genera 409. El carrito permanece intacto después de cotizar. Se
verifican cliente, sucursal y productos activos; se usan los mismos límites y precios
de servidor que en el carrito. La falta de stock permite cotizar: cada renglón indica
ExistenciaDisponible según el inventario activo de la sucursal y la cantidad pedida.

La lista admite pageNumber >= 1 y pageSize de 1 a 100 (por defecto 1 y 10), con orden
descendente de fecha e ID. Sus filtros nunca amplían los permisos del actor. ClienteID
se restringe al cliente autenticado; la sucursal del empleado se aplica por defecto.

### Estados y precios

| Estado actual | Destinos permitidos |
| --- | --- |
| BORRADOR | EMITIDA, ANULADA |
| EMITIDA | ACEPTADA, RECHAZADA, ANULADA |
| ACEPTADA, RECHAZADA, ANULADA | Terminales; no se reabren. |

Ejemplo de PATCH:

```json
{ "estado": "EMITIDA" }
```

Solo un empleado autorizado puede emitir. El propietario cliente o un empleado
autorizado puede anular, aceptar o rechazar conforme a las transiciones. Repetir el
estado actual es idempotente, sujeto a los mismos permisos. Una transición inválida
o editar una cotización emitida/terminal devuelve 409. Se normaliza el estado a
mayúsculas y se rechazan valores desconocidos con 400.

Crear y editar recalcula importes y disponibilidad. Emitir vuelve a validar el
catálogo y recalcula ambos con los datos actuales; después, estos valores quedan
congelados. Aceptar requiere una sucursal activa. Consultar muestra esos importes
almacenados, aunque cambien precios/promociones. Los nombres de producto se consultan
del catálogo actual porque el esquema existente no guarda una copia histórica.
ExistenciaDisponible es informativa y corresponde al cálculo, no garantiza stock
futuro. No se añadió caducidad automática.

Cotizar, emitir, aceptar, rechazar o anular no reserva ni descuenta inventario y no
crea una venta ni registra un pago. Una venta continúa usando su flujo existente,
con sus propias validaciones y precios; no se incorporó conversión automática.

## Integridad y validación

Las escrituras de cabecera, detalles y logs usan transacciones serializables con
reintento completo ante conflictos de concurrencia. Un error posterior revierte
el conjunto. Se conserva el filtro común de errores HTTP y los DTO evitan exponer
entidades o credenciales.

Las pruebas HTTP con PostgreSQL temporal cubren privacidad, permisos por sucursal,
paginación, precios/promociones, cantidades, lotes inválidos sin cambios parciales,
creación concurrente del carrito, retiro de productos inactivos, cotización desde
carrito, estados idempotentes y terminales, precio emitido congelado y rollback
ante fallo del log. También verifican que el inventario permanece sin cambios.
El clúster temporal usa las migraciones ya existentes para sus bases de prueba;
no utiliza la conexión de desarrollo ni Supabase.

Resultado de la suite inicial de H35: **48 aprobadas, 0 fallidas y 0 omitidas**, incluidas
las seis pruebas nuevas de H35. Compilación Release sin advertencias ni errores.

## Integración P05 — 4 de diciembre de 2026

### Carrito de cuenta y de invitado

La tienda usa `/Carritos/actual` para clientes autenticados. Agregar desde la ficha
o el selector de sucursal, actualizar cantidades, quitar y vaciar se guardan en la
API. Los importes y productos activos se toman de su respuesta. Productos inactivos
pueden retirarse o vaciarse, pero no enviarse como pedido.

Redux/localStorage conserva exclusivamente el carrito de invitado. No se copia
el carrito remoto allí ni se usa como respaldo ante un fallo de la consulta privada.
Un error muestra reintento y bloquea el envío con datos desactualizados.

Al iniciar sesión se presenta el carrito de la cuenta y, si quedan productos de
invitado, un aviso ofrece incorporarlos o descartarlos. La incorporación es una
petición explícita a `/Carritos/actual/importar`; la unión usa el máximo de las
cantidades por producto. Por ejemplo, cinco unidades remotas y tres de invitado
conservan cinco. Una nueva referencia de invitado se agrega. El servidor recalcula
precios y valida el conjunto dentro de una transacción serializable.

El carrito de invitado se limpia solo después de confirmar esa operación. Si falla,
se conserva; un reintento del mismo contenido no vuelve a sumar unidades. Si la
unión excede los límites o incluye productos inactivos, se rechaza sin cambios
parciales y el aviso permite descartar el contenido local o corregirlo como invitado.

La sucursal de compra permanece seleccionada por dispositivo: el modelo de carrito
no almacena sucursal. Sus productos/cantidades sí se recuperan desde otra sesión o
dispositivo. Las cotizaciones guardan su propia sucursal de forma persistente.

Login, registro, salida, vencimiento y cambios de cuenta entre pestañas reinician
las cachés privadas de cliente, pedidos, carrito y cotizaciones. Las consultas se
separan por identidad y una respuesta iniciada con otro token se descarta. La
tienda vuelve a consultar el carrito al abrirlo o recuperar el foco; no implementa
sincronización continua mediante WebSockets.

### Pedido desde carrito persistente

`POST /api/Pedidos/desde-carrito` requiere cliente y recibe:

```json
{
  "solicitudID": "4aa28c53-c029-4ceb-9822-650c07fdd160",
  "sucursalID": 1,
  "detallesEsperados": [{ "productoID": 1, "cantidad": 2 }]
}
```

Se leen las cantidades del carrito del token, se validan disponibilidad y precios,
se crea el pedido y se vacía el carrito en la misma transacción. Ante un fallo se
revierten pedido y vaciado. La lista esperada, enviada por la interfaz, rechaza con
409 un carrito cambiado desde otra sesión para que el cliente revise sus cantidades.
No aporta precios ni el propietario. Para consumidores anteriores, esa comparación
es opcional si se omite la lista; la tienda siempre la envía.

Repetir una clave ya confirmada devuelve el pedido existente sin volver a vaciar
el carrito: productos agregados después permanecen intactos. La sucursal debe
coincidir con la de la solicitud original. No se reserva ni mueve stock. La ruta
directa de creación de pedidos de P02 permanece disponible.

### Pantallas de cotización

La tienda ofrece listado paginado y filtro de estado en `/cotizaciones`, alta en
`/cotizaciones/new` y consulta/edición del documento en `/cotizaciones/:id`.
Requieren cuenta de cliente para guardar y consultar sus documentos. Desde el
carrito puede crearse un borrador sin vaciarlo; también hay alta directa por
productos y cantidades. El stock insuficiente no impide cotizar.

El borrador permite agregar, retirar o cambiar cantidades y guardar de nuevo.
La sucursal no se cambia después del alta. Los precios mostrados al editar son
previsiones; guardar o emitir vuelve a calcular precios y disponibilidad. Si hay
cambios locales, deben guardarse o descartarse antes de cambiar el estado.

Administración ofrece listado y consulta/edición en `/cotizaciones` y
`/cotizaciones/:id`. Los gerentes ven su sucursal; el administrador, todas.
Solo empleados autorizados tienen la acción EMITIDA. El cliente puede anular
un borrador, y aceptar/rechazar/anular una cotización emitida según el contrato.
Las emitidas y terminales muestran las líneas de solo lectura. Aceptar no crea
pedidos, ventas, cobros ni movimientos de inventario.

### Evidencia y alcance

La suite completa aprobó 50 pruebas de frontend y 75 de backend. Después de
agregar el control de cantidades esperadas se repitieron las cuatro pruebas de
P05 y todas aprobaron. Ambas aplicaciones compilan y lint no tiene errores
(permanece la advertencia previa de InputRange y los avisos de tamaño de bundles).

Las pruebas de frontend verifican selección del carrito remoto, separación de
invitado, cambio de cuenta, descarte de respuestas tardías, contratos HTTP y
renderizado de estados/edición de cotizaciones. Las pruebas con PostgreSQL temporal
comprueban incorporación concurrente sin duplicados, consulta desde dos sesiones,
checkout con vaciado atómico, reintentos que conservan productos nuevos, rollback
del pedido y cotización emitida con precio congelado.

No se agregan migraciones para P05 ni se escribe en la base de desarrollo.
Continúa pendiente el recorrido interactivo en navegador; las comprobaciones
entre dispositivos se realizaron con dos clientes HTTP y renderizado automatizado.
