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

Resultado de la suite completa: **48 aprobadas, 0 fallidas y 0 omitidas**, incluidas
las seis pruebas nuevas de H35. Compilación Release sin advertencias ni errores.
