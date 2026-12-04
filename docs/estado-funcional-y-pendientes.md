# Estado funcional y pendientes de StoreOnline

Fecha de revisión: **4 de diciembre de 2026**.

## Alcance y criterio

Se revisaron rutas, pantallas, consultas RTK Query, contratos, políticas de acceso,
servicios y pruebas del backend. Se prestó especial atención a datos fijos,
pantallas sin conectar y diferencias entre lo que permite la interfaz y lo que
acepta la API. Este documento registra la revisión inicial y las correcciones posteriores de P01–P09.

Los estados se interpretan así:

| Estado | Significado |
| --- | --- |
| Completa en el alcance indicado | Existe el flujo descrito y no se identificó una implementación pendiente que lo impida. Se indica si la evidencia es código, pruebas HTTP o PostgreSQL. No implica que todo el módulo esté terminado. |
| Parcial | Hay código operativo, pero faltan pasos, integración o correcciones concretas. |
| Disponible solo en backend | El servidor implementa la función, pero las aplicaciones no ofrecen su flujo completo. |
| Pendiente | No se identificó una implementación utilizable de la función revisada. |

No se ejecutaron recorridos manuales en navegador ni cargas contra Supabase. Las
pruebas HTTP de seguridad usan repositorios simulados y las de comercio usan un
clúster PostgreSQL temporal. No se utiliza la base de desarrollo para esos ensayos.
Una compilación correcta no demuestra que un flujo de negocio esté completo.

## Funciones completas dentro de su alcance

| ID | Función | Alcance terminado y evidencia | Límite |
| --- | --- | --- | --- |
| C01 | Registro e identidad del cliente | El backend crea un cliente, devuelve su ID, token y `usuario` con datos persistidos. El registro y login de `clients` guardan la respuesta del servidor. Las pruebas HTTP comprueban dos registros, identidad propia y ausencia de contraseña y privilegios de empleado. | No incluye recuperación de contraseña, verificación de correo ni edición del perfil desde la tienda. |
| C02 | Consulta del perfil y cierre de sesión del cliente | `AccountInfo` dejó de utilizar el cliente fijo: obtiene el ID del token y consulta `/clientes/{id}`. Incluye carga, reintento, redirección si la sesión es inválida y limpieza de caché al salir o cambiar de cuenta. Revisión del frontend y pruebas HTTP del aislamiento de perfiles. | Los estados visuales no se probaron en navegador en esta revisión. |
| C03 | Autenticación y autorización del servidor | JWT firmado, separación `customer`/`employee`, rol del empleado, vigencia, cuenta activa y rechazo de tokens alterados o de otra audiencia. Cambiar rol o sucursal invalida tokens de empleados. Políticas y pruebas en `SecurityTests`. | Menú y rutas de `admin` corregidos; falta validar el recorrido visual de P03. |
| C04 | API pública de catálogo, categorías y marcas | Existen rutas públicas de catálogo paginado, ficha de producto, filtros, categorías y marcas; las consultas usan datos persistidos. Las aplicaciones consumen esas rutas. | Catálogo paginado en P08 y disponibilidad pública corregida en P02; falta recorrido visual. |
| C05 | Reglas de precios y promociones | El servidor selecciona promociones vigentes, valida porcentaje/importe y calcula precios y totales. Las ventas y cotizaciones no dependen de importes manipulados enviados por el navegador. Pruebas de fechas, descuentos, precios e historial. | Edición conjunta y atómica de promoción/asociaciones implementada en P06; falta recorrido visual. |
| C06 | Motor de ventas del backend | Alta de ventas pendientes, identidad del empleado tomada del token, series persistidas, detalles, pago, cancelación, movimientos de stock y transacciones. Pruebas de stock insuficiente, concurrencia, rollback e idempotencia. | El cliente envía un pedido separado que el empleado convierte en venta pendiente (P02). La edición visual de ventas tiene pendientes; ver P04. |
| C07 | Movimiento de traslados en el backend | Alta, autorización de origen/destino, envío que descuenta origen y recepción que incrementa destino. Repetir envío/recepción no duplica el movimiento. La prueba `Transfer_stock_is_conserved_and_only_destination_receives_once` comprueba el ciclo normal y rechazos por sucursal. | Interfaz alineada y anulación cubierta por pruebas adicionales; falta el recorrido interactivo en navegador de P01. |
| C08 | Carrito persistente de la API | Carrito privado por cliente, reemplazo de detalles, actualización de cantidad, eliminación y vaciado, precios de servidor y operaciones atómicas. Incluye pruebas de concurrencia y productos inactivos. | Integrado en clientes; Redux/localStorage se reserva al invitado y su incorporación explícita. Falta recorrido visual de P05. |
| C09 | Cotizaciones persistentes de la API | Alta directa y desde carrito, consulta y listado autorizado, edición de borrador y estados BORRADOR/EMITIDA/ACEPTADA/RECHAZADA/ANULADA. No mueve existencias. Pruebas de propietario, sucursal, precios, estados y rollback. | Tienda y administración integradas; falta recorrido visual de P05. Ver [contrato de carritos y cotizaciones](h35-carritos-y-cotizaciones.md). |
| C10 | Exportación local de respaldo PostgreSQL | El exportador ejecuta `pg_dump` y produce un archivo restaurable. La prueba exporta y restaura en PostgreSQL temporal y verifica limpieza del archivo. | No demuestra carga real en Supabase, programación automática ni funcionamiento del botón del panel. Ver P07. |
| C11 | Cálculo de reportes existentes en backend | Top vendidos, bajo stock y reporte mensual tienen consultas; ventas mensuales filtra ventas pagadas y año. Hay prueba de reportes e historial de precio y controles de sucursal. | No completa todos los reportes académicos ni su interfaz. Ver P09. |
| C12 | Entorno frontend compartido | `admin` y `clients` configuran `envDir` hacia `apps`, utilizan `apps/.env` y cuentan con `apps/.env.example`. Ambas aplicaciones compilan. | Las variables Vite se incorporan al compilar; un cambio exige reiniciar desarrollo o volver a compilar. |

### Fuentes de las funciones completas

- C01–C03: [ClientesController](../backend/API/Controllers/Ventas/ClientesController.cs),
  [ClienteService](../backend/Business/Services/Ventas/ClienteService.cs),
  [AccountInfo](../apps/clients/src/components/account/AccountInfo.jsx),
  [CreateAccount](../apps/clients/src/components/account/CreateAccount.jsx),
  [LoginAccount](../apps/clients/src/components/account/LoginAccount.jsx),
  [sesiones compartidas](../apps/packages/auth/src/index.js),
  [políticas de la API](../backend/API/Program.cs) y
  [SecurityTests](../backend/Tests/SecurityTests.cs).
- C04–C05 y C11: [ProductosController](../backend/API/Controllers/Productos/ProductosController.cs),
  [ProductoQueries](../backend/Data/Queries/ProductoQueries.cs),
  [PromotionPricing](../backend/Common/Utils/PromotionPricing.cs) y
  [DocumentPricingService](../backend/Business/Services/Productos/DocumentPricingService.cs).
- C06–C07: [CommerceOperations](../backend/Business/Services/Ventas/CommerceOperations.cs),
  [CommerceSession](../backend/Data/Repositories/Implementations/CommerceSession.cs) y
  [CommercePostgresTests](../backend/Tests/CommercePostgresTests.cs).
- C08–C09: [CarritoService](../backend/Business/Services/Carritos/CarritoService.cs),
  [CotizacionService](../backend/Business/Services/Cotizaciones/CotizacionService.cs) y
  [CommercePostgresTests](../backend/Tests/CommercePostgresTests.cs).
- C10: [PostgresBackupExporter](../backend/Data/Backups/PostgresBackupExporter.cs) y
  `Backup_runs_real_pg_dump_and_produces_a_restorable_archive` en
  [CommercePostgresTests](../backend/Tests/CommercePostgresTests.cs).
- C12: [configuración de admin](../apps/admin/vite.config.js),
  [configuración de clients](../apps/clients/vite.config.js) y
  [plantilla compartida](../apps/.env.example).

## Estado de los módulos visibles

| Módulo | Estado del flujo completo | Lo implementado | Lo que impide darlo por cerrado |
| --- | --- | --- | --- |
| Cuenta del cliente | Completa para registro, login, consulta y salida | Perfil real y sesión propia, sin el usuario fijo anterior. | Las funciones adicionales de cuenta no están implementadas; no forman parte del alcance C01–C02. |
| Catálogo público | Implementado con validación visual pendiente | Consulta paginada, filtros en URL, marcas, ficha y promociones; estados de error y reintento (P08). | Falta recorrido interactivo; disponibilidad y sucursales usan contratos públicos (P02). |
| Carrito y envío de compra | Implementado con validación visual pendiente | Carrito de cuenta persistente, invitado separado, incorporación explícita y pedido/vaciado atómico. | Falta recorrido de compra en navegador (P02/P05) y despliegue de la migración de pedidos de P02 en otros entornos; ya aplicada en la base local. |
| Cotizaciones de tienda y admin | Implementadas con validación visual pendiente | Listado, alta/edición de borrador, creación desde carrito, emisión por empleado y respuesta del cliente. | Falta recorrido interactivo de P05; cotizar/aceptar no convierte automáticamente en venta. |
| Productos e inventario en admin | Implementado con validación visual pendiente | Guardado atómico de producto/stock, errores propagados y acciones de estado (P06). | Falta recorrido en navegador y carga real de imágenes. |
| Marcas en admin | Implementado con validación visual pendiente | Consulta, alta, edición, imagen y activación/desactivación para empleados autorizados. | Subida externa y recorrido visual sin ensayo real. |
| Clientes en admin | Implementado con validación visual pendiente | Mantenimiento y acciones de estado; contraseña validada en interfaz y servidor (P06). | Falta recorrido interactivo. |
| Usuarios del personal | Implementado con validación visual pendiente | Mantenimiento reservado a administrador, conservación de foto, errores de subida y contraseña validada (P06). | Falta recorrido interactivo y subida externa real. |
| Promociones | Implementado con validación visual pendiente | Promoción y asociaciones guardadas en una transacción; acciones de estado (P06). | Falta recorrido interactivo. |
| Ventas en admin | Parcial | Listado, alta, consulta para edición, alta/baja de líneas y selección de estado. | Guardado conjunto de cantidades, estados y stock implementado; vista “Ver más” agregada. Pendiente validación visual (P04). |
| Traslados | Parcial | Listado, alta y edición de estado, con motor de stock implementado en backend. | Ciclo de estados, detalles de solo lectura, anulación y vista de consulta corregidos; pendiente recorrido en navegador (P01). |
| Sucursales | Implementado con validación visual pendiente | Rutas de listado, consulta, alta, edición y estado reservadas a administrador (P06). | Falta recorrido interactivo. El stock se administra desde productos. |
| Categorías | Implementado con validación visual pendiente | Listado privado paginado, consulta, alta, edición y estado para empleados autorizados (P06). | Falta recorrido interactivo. |
| Logs | Implementada la consulta por sucursal | Tabla paginada y filtros, datos reales de la API; sucursal de la sesión vigente. | No hay consulta global desde la pantalla. |
| Reportes | Lógica y componentes implementados; rediseño pendiente | Top vendidos, bajo stock, año/detalle/gráfica mensual, clientes frecuentes y compras por fechas; alcance por rol (P09). | Rediseño y recorrido interactivo; correo y pagos en línea requieren alcance separado. |
| Respaldos | Código implementado; verificación externa pendiente | Respuesta JSON, errores, cancelación, bloqueo de simultáneos y programación configurable (P07). | La revisión de subida real queda a cargo del usuario; falta recorrido visual. |

## Pendientes confirmados y criterios de cierre

### P01 — Traslados: ciclo de origen, envío, recepción y anulación

**Prioridad: alta. Estado: correcciones implementadas; pendiente recorrido en navegador.**

Actualización del **4 de diciembre de 2026**:

- El origen representa la sucursal que entrega los productos y el destino la que
  los recibe. El gerente crea desde su sucursal; el administrador puede escoger
  otro origen. La búsqueda de productos consulta el inventario del origen.
  Cambiar el origen limpia los productos seleccionados para evitar mezclar stock.
- En SOLICITADO, el origen puede enviar o anular. En ENVIADO, el destino puede
  recibir y el origen puede anular. El administrador dispone de ambas acciones.
  RECIBIDO y ANULADO son finales. El formulario no fuerza una recepción y deja
  las fechas de movimiento al servidor, evitando fechas anteriores al envío.
- La creación valida sucursales diferentes, productos sin repetir y cantidades
  enteras positivas dentro del stock consultado. La API mantiene la comprobación
  definitiva de stock al enviar y obtiene al empleado desde el token.
- El detalle de consulta incluye `productoID`; la tabla representa producto y
  cantidad con un contrato coherente. Una vez guardado el traslado, sus productos
  y cantidades son de solo lectura: el contrato de actualización solo cambia estado.
- `/traslados/:id` ofrece una vista de consulta válida, sin controles de mutación.
  La edición ofrece solo acciones permitidas y el listado incorpora filtro ANULADO.
  Las consultas de traslados e inventario se actualizan tras cambiar el estado.
- Las pantallas muestran errores y reintento de carga, e impiden repetir acciones
  mientras se espera la respuesta del servidor.

**Evidencia:** 31 pruebas de frontend y 62 pruebas de backend aprobadas, sin
fallos ni omisiones. Administración compila y lint no presenta errores (conserva
las dos advertencias previas de la tienda y el aviso de tamaño de bundle).
Hay pruebas de permisos, validación, payloads y renderizado con gerentes de
origen/destino y administrador. Las pruebas HTTP con PostgreSQL
verifican el ciclo normal, rechazo de recepción anticipada, idempotencia de envío
y recepción, anulación antes/después del envío con restitución de stock una sola
vez, permisos de sucursal, administración de otras sucursales y rollback ante
stock insuficiente. Se usa un clúster temporal, sin tocar la base de desarrollo.

**Pendiente para cierre visual:** recorrido completo en navegador con dos gerentes
y un administrador, incluyendo navegación “Ver más”, cambio de origen y errores.
El renderizado automatizado del componente y los ensayos HTTP no sustituyen ese
recorrido interactivo.

Fuentes: [TrasladoForm](../apps/admin/src/pages/forms/TrasladoForm.jsx),
[FormDeTraslado](../apps/admin/src/components/traslado/FormDeTraslado.jsx),
[reglas del formulario](../apps/admin/src/utils/trasladoWorkflow.js),
[pruebas frontend](../apps/admin/test/traslado.test.js),
[pruebas de renderizado](../apps/admin/test/traslado-render.test.js),
[CommerceOperations](../backend/Business/Services/Ventas/CommerceOperations.cs) y
[CommercePostgresTests](../backend/Tests/CommercePostgresTests.cs).

### P02 — Consultas de tienda y envío de pedidos de cliente

**Prioridad: alta. Estado: implementación y pruebas automatizadas completas; despliegue y recorrido de compra en navegador pendientes.**

Actualización del **4 de diciembre de 2026**:

- La tienda consulta sucursales activas y disponibilidad con contratos públicos
  específicos bajo `/tienda`. Ficha, carrito y búsqueda de cotización ya no
  utilizan las rutas administrativas de inventarios, sucursales y productos.
- El carrito envía `POST /pedidos`, con propietario tomado del token, precios y
  promociones calculados por el servidor y validación de stock. Una clave de
  solicitud persistida por cuenta evita duplicados al reintentar el mismo pedido.
- El cliente consulta y anula pedidos pendientes desde `/mis-pedidos`. El gerente
  ve y procesa pedidos de su sucursal; el administrador tiene alcance global.
  La conversión crea una única venta pendiente con precios y stock revisados,
  identidad del empleado desde el token y guardado transaccional conjunto.
- Crear o convertir el pedido no reserva ni mueve stock ni realiza cobros.
  El pago administrativo de la venta mantiene las reglas existentes.
  Las rutas privadas y `POST /ventas` siguen rechazando tokens de cliente.
- El carrito contempla sucursal ausente, errores/reintentos y cambios de productos
  o sucursal al consultar stock; presenta importes estimados y bloquea el envío
  con cantidades inválidas o disponibilidad insuficiente.

**Evidencia:** 67 pruebas de backend y 36 de frontend aprobadas, ambas aplicaciones
compilan y lint no tiene errores (permanece una advertencia previa en InputRange).
Incluye acceso público anónimo/cliente, propietario, sucursal, precios manipulados,
idempotencia, conversión concurrente, pago y rollback de pedido/venta/log. Se usa
PostgreSQL temporal, sin escribir en la base de desarrollo.

**Pendientes de cierre:** aplicar la migración `20261204063352_CustomerOrders` al
entorno de destino y completar el recorrido de compra en navegador. El navegador
integrado agotó el tiempo de conexión y el control del navegador instalado se
interrumpió porque no pudo verificar la URL con suficiente confianza.

El carrito persistente y las pantallas de cotización se integraron posteriormente en P05. Contratos, permisos y migración: [pedidos de clientes](pedidos-de-clientes.md).

### P03 — Roles, sesiones y navegación de administración

**Prioridad: alta. Estado: correcciones implementadas; pendiente recorrido en navegador.**

Actualización del 3 de diciembre de 2026:

- Dashboard, Marcas y Traslados se muestran a Administrador y Gerente. Usuarios
  y sus rutas de consulta, alta y edición requieren Administrador, al igual que
  el botón de respaldo. Los permisos visuales se obtienen del token.
- `ProtectedRoute` exige sesión vigente de empleado con identidad, sucursal y
  rol reconocido. Rechaza sesiones de cliente y revisa vencimiento con la pantalla
  abierta. La API conserva la validación de firma, cuenta activa y autorización.
- Los filtros de ventas, traslados, usuarios y logs y el origen inicial del
  traslado se crean al abrir la pantalla con la sucursal del token vigente.
  Formularios y ficha de producto también obtienen esa sucursal del token.
- Login, salida, vencimiento, respuestas 401 y cambio de token entre pestañas
  limpian las cachés RTK Query. Cambiar de token vuelve a montar las pantallas.
- Configuración y los formularios que muestran al empleado consultan
  `GET /usuarios/actual`. El endpoint exige empleado y toma la identidad del
  token; devuelve perfil actualizado y sucursal sin contraseña.

**Evidencia de esta actualización:** 23 pruebas de frontend y 16 pruebas HTTP
de seguridad aprobadas, compilación de administración correcta y lint sin errores
(conserva las dos advertencias previas de la tienda). Una comprobación con módulos
cargados por Vite verificó el vaciado de todas las cachés y el cambio de sucursal
en filtros y origen sin reimportar módulos.

**Pendiente para cierre visual:** comprobar login sin recarga, cambio de empleado
y sucursal, navegación directa a Usuarios como gerente, rechazo de sesión de
cliente, vencimiento y salida entre pestañas. Las pruebas HTTP usan repositorios
simulados; no sustituyen ese recorrido. Los clientes no necesitan un nuevo `rol_id`.

Fuentes: [SideBar](../apps/admin/src/components/layout/SideBar.jsx),
[ProtectedRoute](../apps/admin/src/components/ProtectedRoute.jsx),
[ventaUtil](../apps/admin/src/utils/ventaUtil.js),
[trasladoUtil](../apps/admin/src/utils/trasladoUtil.js),
[usuarioUtil](../apps/admin/src/utils/usuarioUtil.js),
[logUtil](../apps/admin/src/utils/logUtil.js) y
[Configuracion](../apps/admin/src/pages/Configuracion.jsx).

### P04 — Edición de ventas y guardado conjunto

**Prioridad: alta. Estado: correcciones implementadas y pruebas automatizadas aprobadas; recorrido en navegador pendiente.**

Actualización del **4 de diciembre de 2026**:

- `PUT /ventas/{id}` admite el conjunto completo de productos y cantidades.
  Actualiza líneas existentes, agrega productos y desactiva los omitidos en una
  sola transacción con el recálculo de precios/totales, estado, stock y logs.
  Omitir detalles conserva el contrato anterior de cambio de estado.
- `GET /ventas/{id}` incluye sucursal, total y detalles activos. El formulario
  carga ese documento completo y ya no encadena altas/bajas de líneas con un
  cambio de estado independiente. Al volver a consultar se obtienen las
  cantidades persistidas y el total calculado por el servidor.
- La interfaz ofrece estados válidos según el estado guardado. Permite cancelar
  una venta pagada con restitución de stock; una venta cancelada no puede reabrirse.
  Las líneas de ventas pagadas y canceladas son de solo lectura.
- Cancelar envía solo el estado y conserva los detalles registrados. El formulario
  muestra esas líneas y avisa que los cambios locales de productos no se aplican.
  Las consultas y cachés se actualizan tras el guardado confirmado.
- La sucursal de consulta de productos se toma de la venta guardada, aunque el
  administrador tenga otra sucursal. Los importes y la identidad enviados por el
  navegador no sobrescriben los datos de servidor.
- `/ventas/:id` ofrece la vista “Ver más” sin controles de modificación.
  La pantalla representa errores de carga/guardado y bloquea envíos simultáneos.

**Evidencia:** 44 pruebas de frontend y 71 de backend aprobadas, sin fallos ni
omisiones. Incluyen consulta posterior al guardado, cantidades existentes,
altas/bajas/reactivación, precios de servidor, pago concurrente, cancelación,
permisos de sucursal y rollback de líneas/totales/stock/logs. Administración
compila y lint no tiene errores; permanece una advertencia previa en InputRange
y el aviso de tamaño de bundle de Vite.

**Cierre pendiente:** comprobar en navegador edición, guardado y recarga de
cantidades, pago, cancelación y navegación de consulta. No se requiere una
migración para P04 y las pruebas usan PostgreSQL temporal.

Contratos, estados y reintentos: [edición atómica de ventas](edicion-atomica-de-ventas.md).

### P05 — Carrito y cotizaciones persistentes integrados

**Prioridad: media. Estado: implementación y pruebas automatizadas completadas; recorrido en navegador pendiente.**

Actualización del **4 de diciembre de 2026**:

- Las cuentas de clientes consultan y modifican `/Carritos/actual`. Agregar,
  actualizar cantidades, retirar y vaciar se persisten en servidor y se recuperan
  al volver a consultar desde otra sesión. El invitado conserva su carrito local.
- Al iniciar sesión no se mezclan automáticamente contenidos. Un aviso permite
  incorporar el carrito de invitado mediante una operación atómica que conserva
  la mayor cantidad por producto, o descartarlo. Solo tras confirmar la incorporación
  se limpia la copia local; un reintento no duplica cantidades.
- El envío del pedido usa el carrito persistente y lo vacía dentro de la misma
  transacción. Un fallo revierte ambos cambios. El cliente envía las cantidades que
  espera para detectar cambios desde otra sesión. Repetir un pedido confirmado
  devuelve el existente sin vaciar productos agregados después.
- La tienda lista, filtra, crea, consulta y edita borradores de cotización. Permite
  crearlos desde carrito sin vaciarlo. Las cotizaciones emitidas pueden aceptarse,
  rechazarse o anularse según las transiciones; las líneas emitidas/terminales
  quedan en solo lectura.
- Administración dispone de lista y documento de cotización para editar borradores
  y emitirlos. Gerentes operan su sucursal y administradores tienen alcance global.
  La emisión permanece reservada al empleado; cotizar/aceptar no crea ventas ni
  mueve inventario.
- Login, registro, salida, vencimiento y cambios de cuenta limpian datos privados.
  Una respuesta HTTP iniciada con otro token se descarta. Errores de carga/guardado
  ofrecen reintento; el carrito local no se usa como sustituto de una consulta privada fallida.

**Evidencia:** 50 pruebas de frontend y 75 de backend aprobadas, sin fallos ni
omisiones. Se repitieron las cuatro pruebas específicas de P05 tras agregar la
comparación de cantidades esperadas. Cubren aislamiento, contratos, respuestas
tardías, validación, renderizado, incorporación concurrente, recuperación entre
dos sesiones, cotizaciones, checkout y rollback con PostgreSQL temporal.
Ambas aplicaciones compilan y lint no tiene errores; conserva una advertencia
previa de hooks en InputRange y avisos de tamaño de bundles.

**Cierre pendiente:** recorrido interactivo en navegador de importar invitado,
cambiar cuenta, recargar/cambiar dispositivo y completar emisión/aceptación.
Las pruebas entre sesiones usan clientes HTTP independientes. La sucursal de compra
es local a cada dispositivo porque el modelo de carrito no la almacena. No se
requiere una migración adicional para P05.

Contratos y reglas de incorporación: [carritos y cotizaciones](h35-carritos-y-cotizaciones.md).

### P06 — Formularios administrativos y ciclo de mantenimiento

**Prioridad: media. Estado: implementación y pruebas automatizadas completadas; recorrido en navegador pendiente.**

Actualización del **4 de diciembre de 2026**:

- La edición de producto envía metadatos y stock de su sucursal en una petición.
  Ambos se guardan dentro de una transacción; fallos de inventario o permisos
  revierten el producto. La interfaz espera la confirmación con `.unwrap()`.
- La edición de promoción reemplaza el conjunto de productos junto con sus
  metadatos en una transacción. Las asociaciones se reactivan sin duplicarse;
  un fallo de asociación revierte también la promoción.
- Usuarios conserva la foto existente cuando no hay archivo nuevo. La validación,
  subida y escritura comparten el manejo de errores. Una subida fallida impide
  ejecutar la mutación del usuario.
- Usuarios y clientes requieren al menos seis caracteres al crear o cambiar una
  contraseña. El frontend detiene el envío inválido y el backend también lo
  rechaza. Dejarla vacía al editar conserva la contraseña existente.
- Los listados ofrecen activar/desactivar productos, promociones, marcas,
  clientes, usuarios, sucursales y categorías. Se espera el PATCH y la nueva
  consulta antes de confirmar el estado; los errores permiten reintentar.
- Se registraron rutas y formularios de sucursales y categorías, con consulta,
  alta y edición. Usuarios y sucursales quedan reservados al administrador;
  las otras entidades de mantenimiento admiten administrador y gerente.
- Los formularios bloquean controles durante el guardado y representan errores
  de consulta. Los selectores conservan la selección local ante un error.

**Evidencia:** 57 pruebas de frontend y 79 de backend aprobadas, sin fallos ni
omisiones. Incluyen rollback real de producto/inventario y promoción/asociaciones,
permisos, activación/desactivación, validación de contraseñas, foto conservada,
fallo de subida simulado, contratos JSON y renderizado del formulario compartido.
Administración compila y lint no tiene errores; permanece la advertencia previa
sobre hooks en InputRange y el aviso de tamaño de bundle de Vite.

**Cierre pendiente:** recorrido en navegador de alta, edición, recarga y cambios de
estado con ambos roles; carga real de imágenes contra Supabase. La subida externa
no forma parte de la transacción de PostgreSQL. No se requiere migración para P06;
las pruebas utilizan PostgreSQL temporal.

Contratos y alcance: [mantenimiento administrativo](mantenimiento-administrativo.md).

### P07 — Respaldos: botón manual y automatización

**Prioridad: media. Estado: correcciones de código implementadas; revisión de subida a cargo del usuario.**

Actualización del **4 de diciembre de 2026**:

- El botón espera `startBackup().unwrap()`, bloquea nuevos envíos durante la carga
  y muestra errores del servidor. El éxito indica que el respaldo fue almacenado.
  La ruta y el botón siguen reservados al administrador.
- El endpoint devuelve un objeto JSON: se corrige el fallo de parseo de RTK Query
  que podía representar una exportación correcta como error. Espera exportación
  y almacenamiento antes de responder y transmite el token de cancelación.
- El servicio comparte un bloqueo por proceso entre ejecución manual y programada.
  Un solapamiento devuelve 409 y el bloqueo se libera incluso si falla el respaldo.
  La cancelación por tiempo límite se traduce a 503 con mensaje específico.
- La subida utiliza el token de cancelación del SDK instalado; el exportador
  elimina archivos temporales también cuando falla o se cancela el consumidor.
- Se agregó un servicio de fondo con `Backup:Schedule:Enabled` y
  `Backup:Schedule:IntervalMinutes` (1440 por defecto). La programación está
  desactivada por defecto, exige habilitar respaldos y valida su configuración.
  Espera el intervalo desde el arranque y tras cada ejecución; un fallo se registra
  y no detiene las ejecuciones siguientes.
- La programación requiere la API activa, reinicia su espera al reiniciar y no
  recupera intervalos perdidos. No persiste trabajos ni coordina réplicas; se
  habilita en una sola instancia cuando el despliegue tiene varias.

**Verificación:** 92 pruebas de backend y 58 de frontend aprobadas, sin fallos
ni omisiones. Administración compila y lint no tiene errores; se conservan la
advertencia previa de hooks en InputRange y el aviso de tamaño de bundle de Vite.
Se incluyen pruebas de contrato JSON y errores HTTP, configuración,
concurrencia, recuperación/cancelación del programador y exportación/restauración
con PostgreSQL temporal. Los errores de almacenamiento se simulan; no se realizan
subidas al proyecto Supabase del usuario. No requiere migraciones.

**Alcance acordado:** la comprobación de la subida real queda a cargo del usuario.
Tampoco se certifica el recorrido interactivo del botón mediante estas pruebas.
La configuración real no se habilitó ni se modificó.

Configuración y comportamiento: [respaldos de la API](../backend/API/README.md#respaldos).

### P08 — Catálogo, carrito y manejo de errores visuales

**Prioridad: media. Estado: correcciones de código y pruebas automatizadas completadas; recorrido en navegador pendiente.**

Actualización del **4 de diciembre de 2026**:

- El catálogo incluye Anterior/Siguiente, página actual, total de páginas y cantidad
  de productos. Los extremos y la carga bloquean la navegación inválida. Una página
  que queda fuera del total vuelve a la última válida tras consultar al servidor.
- Página, búsqueda, orden, precio, marcas y categorías se representan en la URL.
  Recargar o volver atrás recupera ese estado. Cambiar filtros vuelve a la primera
  página. Se eliminó el doble efecto de reinicio y la consulta usa solo datos del
  argumento actual, sin mostrar resultados de otra página mientras carga.
- Se distinguen carga, actualización, vacío y error. Productos, marcas y categorías
  ofrecen reintentos separados. El filtro de precio es controlado y no dispara
  consultas por un efecto al montar; el orden visible corresponde a la URL.
- Marcas representa carga, lista vacía y fallo HTTP. La ficha de producto muestra
  ausencia/error y las recomendaciones fallidas tienen su propio reintento sin
  bloquear el producto ni provocar acceso a una lista inexistente.
- Las fichas administrativas de usuario, cliente, marca, producto y promoción
  manejan fallos y registros ausentes antes de acceder a propiedades. Se evita
  mostrar un documento anterior al cambiar ID. La colección de productos maneja
  fallos de sus filtros y no accede a una categoría inexistente. Los logs y la
  colección compartida representan errores y bloquean paginación inválida.
- El encabezado representa fallos de categorías; sus enlaces usan rutas absolutas
  con nombres codificados. El espacio del encabezado se ajusta si cambia su altura.
- `/account` utiliza el perfil real ya disponible en `/account-info`, incluido el
  control de sesión. Se retiró el componente HomePage sin uso y los estilos vacíos.
  El índice sigue siendo el catálogo. El carrito conserva los controles de P02/P05
  para sucursal ausente, errores y disponibilidad.

**Evidencia:** 69 pruebas de frontend aprobadas, sin fallos ni omisiones. Incluyen
contratos de filtros y URL, primera/última página, separación de caché por página,
vacío/error/recuperación, fallos de filtros y recomendaciones, fichas administrativas
y perfil real en `/account`. Ambas aplicaciones compilan y lint no tiene errores
ni advertencias. Vite conserva los avisos de tamaño de bundles.

**Límite:** no se ejecutó el recorrido interactivo en navegador. Las pruebas de
renderizado no certifican el aspecto responsive ni las interacciones de historial,
slider y reintento mediante clic. No se modificaron contratos del backend ni se
requieren migraciones; no fue necesario repetir la suite de backend de P07.

Fuentes: [catálogo](../apps/clients/src/pages/ProductCollection.jsx),
[filtros/URL](../apps/clients/src/utils/catalogFilters.js),
[fichas administrativas](../apps/admin/src/pages/infos/UsuarioInfo.jsx) y
[pruebas de catálogo](../apps/clients/test/catalog-render.test.js).

### P09 — Reportes y requisitos adicionales

**Prioridad: media/baja. Estado: lógica y componentes de reportes implementados; rediseño pendiente por alcance solicitado.**

Actualización del **4 de diciembre de 2026**:

- El Dashboard conserva su ubicación y estilos; se agregaron componentes
  funcionales sin abordar un rediseño. Top vendidos y bajo stock manejan carga,
  vacío y error/reintento. Bajo stock identifica la sucursal de cada inventario.
- Los administradores pueden seleccionar una sucursal y volver a todas. Los
  gerentes usan únicamente su sucursal; la API rechaza consultas de otra. El
  menú de Dashboard ya estaba disponible para ambos roles desde P03.
- Ventas mensuales envía el año elegido, muestra año/mes/producto/cantidad y permite
  consultar todos los meses o uno. La gráfica SVG agrega unidades de los productos
  en doce meses, dejando ceros donde no hay ventas. La gráfica mantiene el año
  completo aunque el detalle se filtre a un mes.
- Se agregaron reportes paginados de clientes frecuentes y compras por rango con
  fechas inclusivas UTC. El ranking ordena por compras y total; el historial de
  compras permite filtrar cliente y abrir el documento de venta.
- Ambos reportes consultan ventas PAGADO y totales persistidos. Excluyen pendientes
  y anuladas, conservando historia de clientes actualmente inactivos. Fechas,
  identificadores, páginas y permisos se validan en servidor; la interfaz valida
  las fechas antes de consultar y reinicia la página al cambiar filtros.

**Alcance pendiente:** rediseño del Dashboard, tablas y gráfica, y recorrido
interactivo en navegador. Correo promocional y cobro en línea requieren definir
integración y reglas por separado. No se agregaron proveedores ni simulaciones de
envío/cobro. PAGADO continúa siendo un estado administrativo. No hay compras a
proveedores: “compras por rango” consulta compras de clientes (ventas pagadas).

**Evidencia:** 95 pruebas de backend y 76 de frontend aprobadas, sin fallos ni
omisiones. Cubren fechas inclusivas, cuentas inactivas, precios históricos,
ventas pagadas, ranking, páginas, roles y sucursales con PostgreSQL temporal;
contratos, filtros, gráfica, tablas y errores del frontend. Administración compila
y lint no presenta errores ni advertencias. Vite conserva el aviso de tamaño de
bundle. No se ejecutó un recorrido interactivo en navegador.

No se requieren migraciones. Contratos y reglas: [reportes funcionales](reportes.md).

## Validación realizada

| Comprobación | Resultado de esta revisión |
| --- | --- |
| `npm test`, desde `apps` | 76 pruebas aprobadas; 0 fallidas y 0 omitidas. Incluyen contratos y renderizado; no sustituyen recorridos interactivos. |
| `npm run lint`, desde `apps` | Sin errores ni advertencias; InputRange dejó de emitir cambios desde un efecto. |
| `npm run build`, desde `apps` | Administración compila nuevamente en P09; tienda verificada en P08, sin cambios en P09. Vite avisa de bundles superiores a 500 kB. |
| `dotnet test` con PostgreSQL temporal | Última ejecución en P09: 95 pruebas aprobadas; 0 fallidas y 0 omitidas. Incluye seguridad HTTP, persistencia, ventas, traslados, concurrencia, precios, carritos, cotizaciones y exportación/restauración de respaldo. |

Comando utilizado para el backend, desde `backend`:

```powershell
$env:STOREONLINE_POSTGRES_TESTS = '1'
$env:STOREONLINE_PG_BIN = 'D:\Apps\PostgreSQL\bin'
dotnet test Tests/StoreOnline.Tests.csproj --no-restore --verbosity minimal
```

La ruta de herramientas PostgreSQL es local a este equipo; debe ajustarse en otro
entorno. El [fixture](../backend/Tests/PostgresFixture.cs) crea un clúster temporal
en loopback y lo elimina al finalizar.

Las pruebas aprobadas del servidor no cierran P01–P09: comprueban contratos y
reglas del backend, pero no que los formularios envíen los datos correctos ni que
la navegación ofrezca todas las acciones. Las diferencias señaladas en frontend
se identificaron siguiendo sus llamadas y comparándolas con esos contratos.

## Orden recomendado para cerrar los pendientes

1. Alinear roles/sesiones de administración (P03), porque afecta acceso y sucursales.
2. Corregir el ciclo visual de traslados (P01) y su validación con dos sucursales.
3. Resolver los contratos públicos/de cliente y el envío de pedidos (P02).
4. Persistir correctamente la edición de ventas (P04).
5. Integrar carrito y cotizaciones persistentes (P05).
6. Cerrar errores y guardados parciales de formularios y respaldos (P06–P07).
7. Completar navegación, errores visuales y reportes (P08–P09).

El anterior usuario fijo de `AccountInfo` está corregido. Las imágenes por defecto,
los valores iniciales `0` de formularios y las etiquetas de categorías del menú
no se clasifican por sí mismos como cuentas simuladas o funciones incompletas.
La lista anterior identifica pendientes por su efecto en un flujo concreto.

## Actualización del esquema local existente

El 4 de diciembre de 2026 se auditó `localhost:5432/store_online`, que tenía tablas
existentes y el historial EF vacío. Se preparó un baseline específico, se creó un
respaldo, se restauró y probó en PostgreSQL temporal y se verificaron las 20 tablas
originales. Tras crear otro respaldo se aplicó el baseline y EF ejecutó las tres
migraciones restantes, incluida `20261204063352_CustomerOrders`. La comprobación
posterior no muestra pendientes. No se borraron filas ni se modificó Supabase.
Detalles y alcance: [baseline local](../backend/Data/README.md#baseline-de-la-base-local-existente).
