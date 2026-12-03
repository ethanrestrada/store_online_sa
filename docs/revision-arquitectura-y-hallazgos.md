# Revisión de arquitectura y hallazgos de StoreOnline

Fecha: 2 de diciembre de 2026.

Estado del diagnóstico original: revisión sin correcciones. El seguimiento de las
correcciones posteriores se registra a continuación sin borrar la evidencia original.

## Estado vigente · correcciones posteriores del 3 de diciembre de 2026

Este apartado prevalece sobre el primer bloque y el diagnóstico histórico que se
conservan debajo. Se corrigieron los P1 y se continuó con las faltas de arquitectura,
consultas, configuración y operación identificadas.

| Hallazgos | Estado actual | Resultado |
| --- | --- | --- |
| H01 | Corregido | Consultas y materialización en Data/Queries, sin Entity Framework ni IQueryable en Business. |
| H02 | Corregido | Filtro HTTP único, errores de negocio diferenciados y detalles internos solo en logs; persistencia traduce errores del proveedor. |
| H03 | Corregido | IBackupService coordina en Business, exportación PostgreSQL en Data y adaptador Supabase en API, con contratos e inyección. |
| H04 | Corregido | Un solo conjunto de DTO en Common.DTOs y paginación en Common.Shared; Common está incluido en la solución. |
| H05 | Corregido | Se mantiene la emisión centralizada de JWT del primer bloque. |
| H06, H09 | Corregido en las rutas actuales | Matriz empleado/gerente/administrador, acceso por sucursal y recurso persistidos, origen/destino de traslado y autoría desde identidad. Clientes y catálogo son compartidos; el cliente solo accede a su propio perfil. |
| H07, H08 | Corregido | Se mantienen DTO sin credenciales, JsonIgnore y comprobación de cuenta activa por petición. |
| H10 | Corregido como protección de instancia | Login limitado a 10 solicitudes/minuto/IP, sin contador distribuido ni confianza automática en headers de proxy. |
| H11 | Corregido | Precios, descuentos, subtotales y totales calculados en el servidor al crear, editar y pagar. |
| H12, H13 | Corregido | PUT/PATCH comparten transiciones de venta y efectos idempotentes sobre stock. |
| H14, H15 | Corregido en operaciones implementadas | Unidad transaccional serializable con reintento completo para venta, detalles, traslados, lotes de inventario y asociaciones de promociones. |
| H16, H17 | Corregido | PUT identifica renglones, comprueba pertenencia y solo permite editar pendientes; total recalculado. |
| H18 | Corregido | Series definitivas basadas en IDs PostgreSQL, sin COUNT + 1; no hay reinicio anual ni reserva en GET. |
| H19, H20, H21 | Corregido | Salida del origen, recepción única en destino, validación de datos/fechas/estados y filtros coherentes. |
| H22 | Corregido | Se mantiene la persistencia del hash correcto al actualizar al cliente. |
| H23, H24, H25 | Corregido | Campo correcto de login, búsqueda real por nombre de categoría y reactivación sin conflicto de seguimiento. Índices únicos respaldan las validaciones en el esquema versionado. |
| H26, H27 | Corregido | Vigencia por instante UTC, límites de descuento y precio histórico independiente de los cambios de promoción. |
| H28 | Corregido para productos/inventario operativo | Filtros de activo y comprobación adicional al confirmar operaciones; consulta administrativa de inactivos sigue disponible. |
| H29, H30 | Corregido | Reportes de ventas pagadas y detalles activos; año explícito o actual UTC en el reporte mensual. |
| H31, H32, H33 | Corregido | Paginación 1–100, orden estable, búsqueda de ventas por nombre O serie y ordenamientos corregidos. |
| H34 | Corregido | Validación coherente y rechazo de renglones duplicados o cantidades inválidas en lotes. |
| H35 | Corregido | Servicios y API de carrito privado y cotizaciones por cliente/sucursal, precios de servidor, estados y transacciones. Sin reserva de stock ni cambios de esquema. Contratos y pruebas en [H35](h35-carritos-y-cotizaciones.md). |
| H36 | Preparado y probado para bases nuevas | Tres migraciones y snapshot versionados; pruebas aplican migraciones desde cero. Falta contrastar/adoptar el esquema real existente. No se ejecutó DDL sobre la conexión del usuario. |
| H37, H38, H39 | Corregido en exportación | pg_dump configurable, pgpass, argumentos estructurados, tiempo límite, ExitCode, archivo único .backup y limpieza. Se exportó y restauró realmente en PostgreSQL temporal. La carga al Supabase del usuario no se ejecutó. |
| H40 | Pruebas y CI implementados | Suite de regresión y workflow GitHub Actions con auditoría y PostgreSQL temporal. El workflow todavía no se ha ejecutado en GitHub. |
| H41 | Corregido y auditado nuevamente | Ningún paquete vulnerable conocido reportado en los seis proyectos, incluyendo Common y Tests. |
| H42 | Corregido | Validación de JWT y formato de conexión al inicio; respaldos opcionales explícitos mediante Backup:Enabled. |
| H43 | Corregido | Resultados materializados antes de serializar; DTO paginado conserva un arreglo y consultas ejecutadas en Data. |

### Validación de la entrega

Corrección posterior del fallo de concurrencia en CI: **51 pruebas aprobadas,
0 fallidas y 0 omitidas** con PostgreSQL temporal. CommerceSession libera la
transacción con DisposeAsync, que revierte únicamente si sigue pendiente,
conserva el error original de commit y limpia el seguimiento antes de reintentar.
Se permiten hasta ocho intentos completos para 40001/40P01, con espera exponencial
limitada y variación aleatoria. Los errores permanentes o de resultado incierto
no se reintentan; si falla la limpieza, se conserva la excepción original y se
detienen los intentos. Nuevas pruebas fuerzan fallos diferidos en COMMIT, verifican
la recuperación y el límite de intentos. La prueba de ocho ventas concurrentes
comprueba cabeceras, series definitivas, detalles, logs e inventario sin cambios.
Los cuatro casos de commit/concurrencia se ejecutaron además tres veces seguidas:
las doce ejecuciones pasaron, con compilación sin advertencias. La comprobación
fue local; GitHub Actions deberá ejecutar el cambio publicado.
No se modificaron migraciones ni el esquema de la base del usuario.

Actualización de H35: **48 pruebas aprobadas, 0 fallidas, 0 omitidas**, incluyendo
seis casos nuevos HTTP/PostgreSQL para carritos y cotizaciones. Se verificaron
privacidad, permisos por sucursal, precios, transiciones, concurrencia, rollback
y ausencia de movimientos de inventario. No se agregaron migraciones ni cambios
de esquema. El contrato está en [H35](h35-carritos-y-cotizaciones.md).

Validación del bloque anterior, conservada como antecedente:

- `dotnet test StoreOnline.sln --configuration Release --no-restore --verbosity minimal`,
  con STOREONLINE_POSTGRES_TESTS=1 y las herramientas PostgreSQL instaladas:
  **42 pruebas aprobadas, 0 fallidas, 0 omitidas**. Compilación sin advertencias.
- Se aplicaron las tres migraciones sobre bases nuevas temporales. Se verificaron
  pagos simultáneos (ventas diferentes y pago repetido), rollback de cabecera/log,
  falta de stock, recepción repetida, precios/autoría, permisos, catálogos, reportes,
  repositorios de carrito/cotización y exportación/restauración efectiva de un dump.
- `dotnet ef migrations has-pending-model-changes`: el modelo coincide con la última migración.
- Auditoría de NuGet con dependencias transitivas: sin vulnerabilidades conocidas
  reportadas. La restauración con avisos NU1901–NU1904 tratados como error también pasó.
- El clúster de pruebas usa loopback TCP y su propio directorio temporal, y se
  detiene/elimina al terminar. No se aplicaron migraciones ni se subieron archivos
  usando las conexiones del usuario.

### Compatibilidad y decisiones de negocio

- Namespaces C#: los contratos pasan de Business.DTOs a Common.DTOs, y PagedResult a
  Common.Shared; la solución completa fue actualizada. Los contratos JSON conservan
  sus campos salvo los datos sensibles retirados y las ampliaciones documentadas.
- El PUT de detalle necesita DetalleVentaID. Los importes recibidos de venta se
  ignoran; se recalculan al pagar. Las ventas pagadas/canceladas no admiten edición.
- Series definitivas: año del documento más ID global; el contador no reinicia al
  cambiar de año. GET de serie devuelve un marcador AUTOMATICA y no reserva nada.
- Envío descuenta origen; recepción acredita destino. Anular un enviado representa
  devolución al origen. Un recibido no se anula con esa transición.
- Fechas sin zona se interpretan como UTC; promociones usan los instantes de
  inicio/fin. Reporte mensual admite anio; por defecto usa el año UTC actual.
- El histórico expresa el descuento como importe FIJO aplicado según los precios
  persistidos. Documentos antiguos que no guardaron PrecioOriginal requieren revisión
  de datos; no se inventaron ni actualizaron importes históricos.
- Respaldos deshabilitados por defecto. Hay que habilitarlos y configurar Supabase;
  las pruebas no utilizaron el proyecto Supabase ni la base de desarrollo del usuario.

### Pendientes externos y de alcance

1. Contrastar el esquema existente y preparar su baseline. Revisar las migraciones
   y Data/Sql/20261203_existing_database_indexes.sql antes de aplicar nada. El script
   falla si detecta duplicados o stock negativo y no borra filas.
2. Verificar conectividad, permisos y carga real al bucket privado de Supabase con
   la configuración del despliegue; la exportación y restauración local sí se probaron.
3. Ejecutar el workflow al publicar los cambios en GitHub; aquí se verificó localmente
   la misma restauración con auditoría y la suite, no una ejecución remota.
H35 se completó posteriormente: la API comercial de carritos y cotizaciones está
implementada según [su contrato](h35-carritos-y-cotizaciones.md). Los otros pendientes
de esta lista conservan su alcance.

## Seguimiento de correcciones · 3 de diciembre de 2026

Historial del primer bloque: seguridad de acceso, credenciales e identidad.
Su estado parcial corresponde a esa entrega; el cuadro vigente figura arriba.

| Hallazgo | Estado | Resultado y alcance |
| --- | --- | --- |
| H05 | Corregido | Emisión de JWT centralizada en un adaptador de API; ClienteService ya no firma tokens ni depende de IConfiguration para ello. |
| H06 | Control inicial aplicado | Denegación anónima por defecto, separación empleado/cliente y rol administrador para usuarios y respaldos. Pendiente la autorización por recurso y sucursal de H09. |
| H07 | Corregido | Consulta de cliente devuelve ClienteGetDTO; JsonIgnore protege también los campos de contraseña de las entidades de usuario y cliente. |
| H08 | Corregido para cuentas inactivas | Login rechaza inactivos y los tokens se contrastan con el estado de cuenta en cada solicitud. La cuenta eliminada tampoco conserva acceso. |
| H09 | Parcial; sigue abierto | Tokens con ID estable, tipo de actor, rol y sucursal; cliente limitado a su propio perfil. Faltan aislamiento entre sucursales, permisos por recurso y atribución de UsuarioID desde la identidad en las operaciones de negocio. |
| H22 | Corregido | ClienteRepository asigna el hash a clienteDb y conserva el existente cuando no se proporciona cambio. |
| H40 | Parcial; sigue abierto | Proyecto de pruebas incorporado a la solución; cubre este bloque. Faltan pruebas de los demás módulos y CI. |
| H41 | Corregido para el aviso identificado | NuGet.Packaging y NuGet.Protocol fijados en 6.12.5 en API; la resolución de Tests también utiliza 6.12.5. Auditoría completa con dependencias transitivas sin vulnerabilidades conocidas reportadas. |

Las políticas usan el nombre normalizado `administrador`, ya presente como rol en
el código; no presuponen IDs de roles. Las operaciones internas restantes requieren
un empleado activo, pero todavía no existe una matriz completa de permisos por
caso de uso. No se declara H09 resuelto ni se declara la API lista para exposición
de producción.

Compatibilidad: los JWT anteriores dejan de ser aceptados y requieren nuevo login.
Las cuentas se verifican contra persistencia en cada petición. Al reactivar una
cuenta, un token anterior no vencido puede volver a funcionar si nombre, rol y
sucursal coinciden; no se añadió revocación permanente ni cierre de sesiones por
cambio de contraseña.

Validación de este bloque: pruebas HTTP con JWT real y repositorios simulados,
sin acceso a PostgreSQL/Supabase; persistencia del campo de contraseña comprobada
en un nuevo contexto EF en memoria. El proveedor en memoria no valida restricciones,
SQL, transacciones ni concurrencia de PostgreSQL. Resultado: 15 pruebas aprobadas,
cero fallidas y cero omitidas mediante `dotnet test StoreOnline.sln --configuration
Release --no-restore --verbosity minimal`. En esa ejecución inicial permanecían
los avisos NU1901 de H41, corregidos posteriormente según el apartado siguiente.

### Corrección de dependencias vulnerables · H41

La auditoría inicial confirmó NuGet.Packaging 6.12.1 y NuGet.Protocol 6.12.1,
introducidos por Microsoft.VisualStudio.Web.CodeGeneration.Design 10.0.3 y su
cadena de herramientas. Ambos compartían el aviso de gravedad baja
[GHSA-g4vj-cjjj-v7hg](https://github.com/advisories/GHSA-g4vj-cjjj-v7hg).

Como la versión disponible de las herramientas todavía depende de esa rama, se
agregaron referencias explícitas a los dos paquetes en versión 6.12.5, que contiene
la corrección. Las referencias se propagan al proyecto de pruebas. No se
suprimieron NU1901 ni la auditoría. Cuando las herramientas incluyan dependencias
corregidas, se podrá revisar la necesidad de mantener estas referencias explícitas.

Validación posterior:

- `dotnet restore StoreOnline.sln --disable-parallel`: correcto, sin NU1901.
- `dotnet list StoreOnline.sln package --vulnerable --include-transitive --format json`:
  ningún paquete vulnerable reportado en los cinco proyectos de la solución,
  según las fuentes consultadas en esta ejecución.
- Archivos de resolución de API y Tests: ambos paquetes en 6.12.5.
- `dotnet test StoreOnline.sln --configuration Release --no-restore --verbosity minimal`:
  compilación satisfactoria y 15 pruebas aprobadas, cero fallidas u omitidas.

Esta comprobación no equivale a garantizar ausencia de vulnerabilidades futuras
ni a haber ejecutado los generadores de código de Visual Studio.

## Alcance y límites del diagnóstico original

Se revisaron las referencias de los proyectos, el arranque de la API, los
controladores y contratos, servicios, repositorios, entidades, configuración y
respaldos. Se siguieron los flujos de autenticación, clientes, productos,
inventarios, promociones, ventas, detalles, sucursales y traslados. También se
revisó el estado de carritos y cotizaciones y la presencia de pruebas y de
versionado del esquema.

La solución principal compila en Release con .NET 10: cero errores y dos
advertencias NU1901. Se ejecutó `dotnet build StoreOnline.sln --configuration
Release --no-restore --verbosity quiet`. Es una compilación incremental; no se
interpreta la ausencia de otros avisos como una compilación limpia completa.

No se conectó a PostgreSQL ni Supabase, no se ejecutaron escrituras de negocio,
respaldos ni migraciones. Los escenarios descritos son comprobaciones propuestas,
no pruebas de integración ya ejecutadas. «Confirmado» significa visible en el
código; los efectos sujetos a restricciones, triggers o datos externos se indican
expresamente. Esta revisión cubre los problemas identificables en el material
disponible y no garantiza la ausencia de otros defectos.

Los cambios de .NET 10 y configuración de las tareas anteriores permanecen en el
directorio de trabajo. La revisión original solo agregó este documento; las
correcciones posteriores figuran en el seguimiento. No se incluyen
contraseñas, claves ni valores sensibles de configuración.

## Criterio arquitectónico

La estructura existente es una arquitectura por capas tradicional:

```text
API -> Business -> Data -> Entities
          |                   ^
          +-------------------+
```

La dependencia de Business hacia Data no constituye por sí misma una falta en
este modelo. Tampoco es incorrecto que el punto de composición de la API registre
DbContext y repositorios. No se presupone una migración a Clean Architecture ni
se exige crear proyectos adicionales. Los problemas están en responsabilidades
de persistencia, infraestructura y transporte que atraviesan las fronteras.

Prioridades:

- **P1:** resolver antes de exponer la API o confiar en operaciones de negocio;
  afecta acceso, confidencialidad o integridad de datos.
- **P2:** corregir para asegurar funcionalidad, contratos y mantenibilidad.
- **P3:** mejora de organización o reproducibilidad de menor urgencia.

En el diagnóstico original todos los hallazgos quedaron **pendientes de corrección**;
el estado vigente figura en el cuadro de correcciones posteriores, al inicio del archivo.
Las brechas de alcance y
las mejoras preventivas se identifican como tales, sin presentarlas como fallos
reproducidos en producción.

## Arquitectura y contratos

### H01 · P2 · Consultas de persistencia repartidas entre Data y Business

- **Evidencia:** [IProductoRepository](../Data/Repositories/Interfaces/Productos/IProductoRepository.cs), métodos que devuelven `IQueryable`; [ProductoService](../Business/Services/Productos/ProductoService.cs), `BuscarProductos` y métodos paginados, con `Include`, `EF.Functions`, `CountAsync` y `ToListAsync`. El patrón aparece en otros servicios.
- **Impacto:** Business conoce el proveedor y construye y ejecuta consultas; el repositorio no encapsula el acceso a datos. Las pruebas aisladas requieren comportamiento de Entity Framework.
- **Criterio de corrección:** definir consultas de repositorio con filtros y resultados explícitos, conservando las reglas de negocio en Business.
- **Comprobación propuesta:** probar búsquedas y paginación a través del contrato del repositorio y probar Business sin un proveedor EF.

### H02 · P2 · Excepciones de infraestructura cruzan capas y alteran los estados HTTP

- **Evidencia:** [ProductosController](../API/Controllers/Productos/ProductosController.cs) captura `DbUpdateException`; [UsuarioService](../Business/Services/Usuarios/UsuarioService.cs), [ClienteService](../Business/Services/Ventas/ClienteService.cs), [VentaService](../Business/Services/Ventas/VentaService.cs) y [TrasladoService](../Business/Services/Sucursales/TrasladoService.cs) envuelven excepciones de ausencia en `InvalidOperationException` en varios métodos. Los controladores suelen traducir esta última a 400.
- **Impacto:** recursos inexistentes pueden producir 400 en lugar de 404; errores internos pueden aparecer como errores del cliente. Recrear excepciones solo con `ex.Message` pierde contexto. Las respuestas que interpolan `{ex}` pueden revelar trazas y detalles de persistencia.
- **Criterio de corrección:** acordar errores de negocio y su traducción HTTP; registrar detalles internos y devolver mensajes públicos consistentes.
- **Comprobación propuesta:** ausencia, validación, conflicto y fallo de base de datos deben producir respuestas distintas sin trazas internas.

### H03 · P2 · Respaldos mezclan negocio e infraestructura sin contrato

- **Evidencia:** [BackupService](../Business/Utils/BackupService.cs) crea procesos, archivos y clientes Supabase y lee configuración; [BackupController](../API/Controllers/Usuarios/BackupController.cs) depende directamente de esa clase concreta.
- **Impacto:** la coordinación del respaldo queda ligada al sistema operativo y al proveedor de almacenamiento; probar el flujo exige esas dependencias reales.
- **Criterio de corrección:** separar la coordinación de los adaptadores de exportación y almacenamiento mediante contratos, dentro de la organización por capas acordada.
- **Comprobación propuesta:** simular fallos de exportación y de carga sin ejecutar procesos ni acceder a Supabase.

### H04 · P3 · Common está desconectado y duplica DTOs

- **Evidencia:** [Common/DTOs](../Common/DTOs/ProductoDTO.cs) y [Business/DTOs](../Common/DTOs/ProductoDTO.cs) contienen contratos equivalentes con diferencias; [StoreOnline.sln](../StoreOnline.sln) no incluye Common y los proyectos principales no lo referencian.
- **Impacto:** hay dos versiones de contratos, una fuera de la compilación habitual de la solución. Por ejemplo, difiere la nulabilidad del inventario inicial.
- **Criterio de corrección:** decidir una ubicación única para cada contrato y el propósito de Common; incluirlo o retirarlo según esa decisión.
- **Comprobación propuesta:** la compilación habitual debe cubrir todos los contratos utilizados y no dejar copias divergentes.

### H05 · P2 · Emisión de JWT duplicada y distribuida

- **Evidencia:** [UsuariosController](../API/Controllers/Usuarios/UsuariosController.cs), [ClientesController](../API/Controllers/Ventas/ClientesController.cs) y `AgregarConTokenAsync` en [ClienteService](../Business/Services/Ventas/ClienteService.cs) construyen tokens por separado.
- **Impacto:** firma, vigencia e identidad pueden divergir entre login y registro; un servicio de negocio también asume detalles de autenticación del transporte.
- **Criterio de corrección:** centralizar la emisión mediante un contrato y una configuración común; definir explícitamente los tipos de identidad. Complementa H09.
- **Comprobación propuesta:** los tokens de cada flujo deben compartir las reglas acordadas de firma, emisor, audiencia y claims obligatorios.

## Seguridad e identidad

### H06 · P1 · La autenticación está configurada, pero los endpoints no exigen autorización

- **Evidencia:** [Program](../API/Program.cs) registra JWT y `AddAuthorization`, pero no una política global que requiera autenticación. Los controladores no tienen `[Authorize]` ni los endpoints `RequireAuthorization`.
- **Impacto:** la API admite solicitudes anónimas a creación de usuarios con RolID, cambios de inventario, clientes, ventas, logs y ejecución de respaldos. CORS no sustituye esos controles.
- **Criterio de corrección:** definir operaciones públicas y proteger el resto con autenticación y permisos por rol/caso de uso.
- **Comprobación propuesta:** solicitudes sin token a operaciones privadas deben recibir 401; identidades sin permiso, 403. Login y registro público deben conservar el comportamiento acordado.

### H07 · P1 · La consulta de cliente expone el hash de contraseña

- **Evidencia:** `GET api/Clientes/{id}` en [ClientesController](../API/Controllers/Ventas/ClientesController.cs) retorna `Cliente`; [ClienteService](../Business/Services/Ventas/ClienteService.cs), `ObtenerPorIdAsync`, devuelve la entidad sin proyectarla. [Cliente](../Entities/Ventas/Cliente.cs) tiene `Contrasena` pública y sin exclusión de serialización.
- **Impacto:** la respuesta incluye el hash BCrypt, además de datos personales. H06 permite acceder a la ruta sin autenticación.
- **Criterio de corrección:** devolver un DTO explícito que nunca incluya credenciales y aplicar el acceso correspondiente.
- **Comprobación propuesta:** comprobar el JSON de respuesta y asegurar que no contiene contraseña, hash ni campos internos de autenticación.

### H08 · P1 · Las cuentas inactivas pueden autenticarse

- **Evidencia:** `Autenticar` en [UsuarioService](../Business/Services/Usuarios/UsuarioService.cs) y [ClienteService](../Business/Services/Ventas/ClienteService.cs) comprueba contraseña, pero no `Activo`; los repositorios consultan por nombre sin filtrar ese estado.
- **Impacto:** desactivar una cuenta no impide un nuevo login. Tampoco se observa una comprobación por solicitud que invalide tokens ya emitidos al desactivar al titular.
- **Criterio de corrección:** rechazar cuentas inactivas y definir el efecto de la desactivación sobre sesiones existentes.
- **Comprobación propuesta:** probar login y acceso con tokens anteriores y posteriores a la desactivación, según la política elegida.

### H09 · P1 · Los tokens no identifican adecuadamente al titular ni su alcance

- **Evidencia:** [ClientesController](../API/Controllers/Ventas/ClientesController.cs) y `AgregarConTokenAsync` en [ClienteService](../Business/Services/Ventas/ClienteService.cs) emiten JWT sin claims del cliente. [UsuariosController](../API/Controllers/Usuarios/UsuariosController.cs) agrega nombre y rol, pero no identificador estable ni sucursal. Los DTOs de ventas y traslados aceptan identificadores de usuario y sucursal enviados por el solicitante.
- **Impacto:** el servidor no puede atribuir de forma fiable una operación al cliente usando esos tokens; no se comprueba pertenencia a sucursal ni titularidad del recurso y se puede falsear la atribución del log mediante UsuarioID.
- **Criterio de corrección:** incorporar identidad estable y tipo de actor; derivar la atribución desde la identidad autenticada y verificar el alcance sobre cada recurso.
- **Comprobación propuesta:** un cliente no debe operar sobre datos de otro ni un empleado sobre sucursales no autorizadas; manipular UsuarioID no debe alterar la autoría.

### H10 · P2 · Falta protección explícita contra intentos repetidos de login

- **Evidencia:** los endpoints de login de usuarios y clientes y [Program](../API/Program.cs) no configuran limitación de intentos, bloqueo temporal ni rate limiting.
- **Impacto:** brecha preventiva: el repositorio no aporta protección de aplicación contra intentos automatizados de contraseña. No se verificó si existe protección externa en el despliegue.
- **Criterio de corrección:** definir límites por identidad/origen y una política de recuperación y registro, considerando el proxy de producción.
- **Comprobación propuesta:** superar el límite debe activar una respuesta controlada sin bloquear permanentemente al usuario legítimo.

## Ventas e inventario

### H11 · P1 · Precios, subtotales y total de venta se aceptan del cliente

- **Evidencia:** `AgregarAsync` en [VentaService](../Business/Services/Ventas/VentaService.cs) copia Total, PrecioUnitario, PrecioOriginal, Subtotal, Cantidad y PromocionID desde el DTO. Solo valida algunos campos de cabecera y que existan detalles; no usa `ValidarDetalle` ni calcula el importe desde catálogo y promociones.
- **Impacto:** se pueden enviar importes inconsistentes y cantidades inválidas; su persistencia depende de restricciones externas no verificadas. El servidor no garantiza la integridad comercial de la venta.
- **Criterio de corrección:** validar cada renglón y calcular precios autorizados, descuento, redondeo, subtotal y total en el servidor.
- **Comprobación propuesta:** manipular total, precio, descuento o cantidad debe rechazarse o recalcularse de acuerdo con reglas explícitas.

### H12 · P1 · Actualizar una venta repite movimientos de stock y admite transiciones incoherentes

- **Evidencia:** `ActualizarAsync` en [VentaService](../Business/Services/Ventas/VentaService.cs) reduce existencias siempre que recibe PAGADO y las aumenta siempre que recibe CANCELADO; no compara el estado anterior ni valida aquí el conjunto de estados permitido.
- **Impacto:** repetir PAGADO descuenta de nuevo; cancelar una venta pendiente aumenta stock que nunca salió; repetir CANCELADO vuelve a aumentarlo.
- **Criterio de corrección:** definir transiciones y hacer el efecto de cada transición idempotente, usando el estado persistido y la sucursal de la venta.
- **Comprobación propuesta:** repetir solicitudes y recorrer pendiente→pagado→cancelado debe producir cada movimiento una sola vez; los saltos no permitidos deben rechazarse.

### H13 · P1 · El PATCH de estado omite los efectos sobre inventario

- **Evidencia:** `CambiarEstadoAsync` en [VentaService](../Business/Services/Ventas/VentaService.cs), usado por `PATCH api/Ventas/{id}/estado`, únicamente llama al repositorio para guardar el estado. El PUT ejecuta una lógica distinta.
- **Impacto:** la misma transición puede afectar o no el stock según el endpoint utilizado.
- **Criterio de corrección:** ambos endpoints deben invocar el mismo caso de uso y respetar las mismas invariantes.
- **Comprobación propuesta:** completar o cancelar por cualquiera de las rutas debe producir el mismo estado, movimientos y auditoría.

### H14 · P1 · Las operaciones compuestas no son atómicas

- **Evidencia:** [VentaService](../Business/Services/Ventas/VentaService.cs) guarda cabecera, log y después stock mediante repositorios con `SaveChangesAsync` independientes. [TrasladoService](../Business/Services/Sucursales/TrasladoService.cs) guarda estado antes de aumentar existencias. [InventarioService](../Business/Services/Productos/InventarioService.cs) guarda cada actualización del lote por separado en varios flujos.
- **Impacto:** un fallo intermedio deja una operación parcialmente aplicada: venta pagada sin stock descontado, log ausente o algunos productos actualizados y otros no. La transacción implícita de un único SaveChanges no abarca las llamadas anteriores.
- **Criterio de corrección:** delimitar una unidad transaccional por caso de uso para los cambios que deban confirmarse juntos.
- **Comprobación propuesta:** provocar un fallo en el segundo producto o en el registro asociado y verificar rollback de todos los cambios relacionados.

### H15 · P1 · El stock se actualiza sin control de concurrencia

- **Evidencia:** `ReducirStockAsync` y `AumentarStockAsync` en [InventarioService](../Business/Services/Productos/InventarioService.cs) leen Stock, hacen la operación en memoria y guardan el valor. [Inventario](../Entities/Productos/Inventario.cs) y [AppDbContext](../Data/AppDbContext.cs) no configuran token de concurrencia; las actualizaciones no son decrementos condicionales atómicos.
- **Impacto:** dos solicitudes pueden aprobarse sobre el mismo stock y sobrescribir el movimiento de la otra. No se verificaron posibles mecanismos externos de PostgreSQL.
- **Criterio de corrección:** aplicar control transaccional/concurrencia y garantizar disponibilidad al confirmar, no solamente al leer.
- **Comprobación propuesta:** ejecutar ventas simultáneas sobre stock limitado y verificar que solo se confirman las unidades disponibles y no se pierden movimientos.

### H16 · P1 · El PUT de detalles no puede identificar el renglón a actualizar

- **Evidencia:** [DetalleVentaDTO](../Common/DTOs/VentaDTO.cs) carece de DetalleVentaID. `ActualizarAsync` en [DetalleVentaService](../Business/Services/Ventas/DetalleVentaService.cs) crea entidades sin asignarlo; [DetalleVentaRepository](../Data/Repositories/Implementations/Ventas/DetalleVentaRepository.cs) busca por ese identificador, que queda en cero.
- **Impacto:** para registros con identificadores normales, la actualización termina como detalle inexistente. La ruta no tiene la información necesaria para cumplir su contrato.
- **Criterio de corrección:** acordar un identificador de renglón y verificar su pertenencia a la venta antes de modificarlo.
- **Comprobación propuesta:** actualizar un detalle existente debe cambiar exclusivamente ese renglón; un ID ajeno a la venta debe rechazarse.

### H17 · P1 · Los detalles se modifican al margen de las invariantes de la venta

- **Evidencia:** [DetalleVentaService](../Business/Services/Ventas/DetalleVentaService.cs) agrega, modifica y activa/desactiva renglones sin consultar el estado de la venta, recalcular su Total ni ajustar los movimientos ya aplicados. `ValidarDetalle` permite VentaID igual a cero y no comprueba la ecuación del subtotal.
- **Impacto:** se puede alterar una venta pagada sin reflejar esos cambios en stock o cabecera. PrecioOriginal se asigna al objeto existente en el alta, pero la actualización por lote del repositorio no copia ese campo.
- **Criterio de corrección:** gobernar las modificaciones desde el agregado/caso de uso de venta y definir cuándo se bloquean o generan ajustes.
- **Comprobación propuesta:** editar o desactivar un renglón pagado debe rechazarse o generar un ajuste consistente; los importes históricos deben conservar coherencia.

### H18 · P1 · Las series se generan mediante COUNT + 1

- **Evidencia:** `GenerarSerieVentaAsync` y `GenerarSerieTrasladoAsync` en [VentaService](../Business/Services/Ventas/VentaService.cs) y [TrasladoService](../Business/Services/Sucursales/TrasladoService.cs) cuentan registros por año y suman uno. El año se toma del reloj, pero el conteo usa la fecha del documento. Traslados verifica la serie recibida y luego genera otra.
- **Impacto:** solicitudes simultáneas obtienen la misma serie. Fechas retroactivas/futuras pueden desalinear el conteo. Una restricción única externa evitaría duplicados persistidos, pero convertiría la carrera en un fallo de operación.
- **Criterio de corrección:** reservar numeración de forma atómica y definir el año comercial. El generador estático de [GenerarSerie](../Business/Utils/GenerarSerie.cs), además de no usarse aquí, tampoco resuelve reinicios o múltiples procesos.
- **Comprobación propuesta:** crear documentos simultáneos, reiniciar la API y usar fechas de otro año sin repetir series.

## Traslados

### H19 · P1 · El traslado no descuenta existencias de la sucursal de origen

- **Evidencia:** [TrasladoService](../Business/Services/Sucursales/TrasladoService.cs) crea el traslado y aumenta stock al recibirlo, pero no llama a `ReducirStockAsync` al solicitarlo, enviarlo o recibirlo. El PATCH de estado tampoco mueve stock.
- **Impacto:** el flujo implementado puede aumentar las existencias totales entre sucursales en lugar de transferirlas. No se verificó si hay triggers externos que hagan el movimiento.
- **Criterio de corrección:** definir reserva/salida, recepción y devolución por anulación, conservando las unidades entre origen, tránsito y destino.
- **Comprobación propuesta:** trasladar N unidades debe reducir origen y aumentar destino exactamente N, según la política de tránsito acordada.

### H20 · P1 · La recepción puede repetirse y acreditarse a una sucursal enviada por el cliente

- **Evidencia:** `ActualizarAsync` en [TrasladoService](../Business/Services/Sucursales/TrasladoService.cs) aumenta existencias cada vez que recibe RECIBIDO y usa `TrasladoPutDTO.SucursalID`, sin obtener SucursalDestinoID ni comprobar el estado anterior del documento.
- **Impacto:** se puede acreditar varias veces el mismo traslado o acreditar una sucursal distinta del destino persistido.
- **Criterio de corrección:** resolver el destino desde el documento y permitir una sola recepción válida; integrar con H14 y H19.
- **Comprobación propuesta:** repetir recepción no debe volver a sumar; cambiar SucursalID en el cuerpo no debe redirigir existencias.

### H21 · P2 · La validación y persistencia de datos del traslado están incompletas

- **Evidencia:** [TrasladoService](../Business/Services/Sucursales/TrasladoService.cs) no rechaza origen igual a destino ni valida cada cantidad y ProductoID en el alta. El PUT acepta Estado sin la validación del PATCH. [TrasladoPutDTO](../Common/DTOs/TrasladoDTO.cs) contiene FechaEnvio, pero el servicio/repositorio no la actualizan. El filtro `pendiente` consulta PENDIENTE aunque el alta usa SOLICITADO.
- **Impacto:** hay estados y datos incoherentes, campos aceptados que no se guardan y filtros que no recuperan las solicitudes recién creadas.
- **Criterio de corrección:** unificar estados, validar renglones, sucursales y cronología, y dar comportamiento explícito a cada campo del contrato.
- **Comprobación propuesta:** rechazar cantidades no positivas y origen=destino; verificar persistencia de fechas y resultados del filtro de solicitudes.

## Usuarios, clientes y catálogos

### H22 · P1 · La actualización de contraseña del cliente no se persiste

- **Evidencia:** `ActualizarAsync` en [ClienteRepository](../Data/Repositories/Implementations/Ventas/ClienteRepository.cs) ejecuta `cliente.Contrasena = cliente.Contrasena` en vez de actualizar la entidad cargada `clienteDb`. El servicio sí genera un hash nuevo.
- **Impacto:** la API puede confirmar un cambio mientras la contraseña anterior sigue vigente.
- **Criterio de corrección:** persistir el hash en la entidad correcta; mantener la contraseña cuando no se solicita cambiarla.
- **Comprobación propuesta:** cambiar contraseña, recargar desde otra sesión y confirmar que solo la nueva permite iniciar sesión.

### H23 · P2 · La validación de duplicados de usuario utiliza el campo incorrecto

- **Evidencia:** `ValidarUsuario` en [UsuarioService](../Business/Services/Usuarios/UsuarioService.cs) llama a `ExisteNombreUsuarioAsync(usuario.Nombre, usuarioId)`, pero [UsuarioRepository](../Data/Repositories/Implementations/Usuarios/UsuarioRepository.cs) compara NombreUsuario.
- **Impacto:** no detecta el nombre de login duplicado y puede rechazar un nombre personal que coincida con otro login. La restricción real de la base, si existe, solo actúa después.
- **Criterio de corrección:** validar el campo de login normalizado y asegurar la unicidad correspondiente en persistencia.
- **Comprobación propuesta:** dos personas con igual nombre personal pueden tener logins distintos; dos logins iguales deben producir un conflicto controlado.

### H24 · P2 · La comprobación de categoría duplicada nunca cumple su propósito

- **Evidencia:** `ActualizarAsync` en [CategoriaProductoService](../Business/Services/Productos/CategoriaProductoService.cs) obtiene la categoría por el mismo ID y luego exige que ese ID sea distinto; no consulta por nuevoNombre.
- **Impacto:** renombrar una categoría con el nombre de otra no se detecta en el servicio. El resultado final depende de la unicidad externa.
- **Criterio de corrección:** comprobar el nombre normalizado excluyendo el ID actual y traducir conflictos concurrentes.
- **Comprobación propuesta:** renombrar A como B existente debe rechazarse, pero conservar el nombre de A debe permitirse.

### H25 · P2 · La reactivación de marca y categoría puede adjuntar dos entidades con el mismo ID

- **Evidencia:** [MarcaService](../Business/Services/Productos/MarcaService.cs) y [CategoriaProductoService](../Business/Services/Productos/CategoriaProductoService.cs) consultan por nombre y llaman a ActivarAsync si está inactiva. Sus repositorios devuelven la entidad con seguimiento y después usan `Attach` sobre otra instancia parcial con el mismo ID.
- **Impacto:** con el mismo DbContext de la solicitud, EF puede rechazar el segundo objeto por conflicto de seguimiento; la reactivación por alta falla en esa ruta.
- **Criterio de corrección:** mantener una única instancia por clave en el contexto o actualizar el estado mediante una estrategia coherente.
- **Comprobación propuesta:** registrar de nuevo una marca/categoría inactiva debe reactivarla sin excepción ni duplicado.

### H26 · P1 · Las promociones no garantizan vigencia ni descuentos válidos

- **Evidencia:** `ValidarPromocionAsync` en [PromocionService](../Business/Services/Productos/PromocionService.cs) solo exige tipo no vacío y valor positivo; no limita porcentaje, tipo ni orden de fechas. [ProductoService](../Business/Services/Productos/ProductoService.cs) elige la última promoción activa por ID sin comparar FechaInicio/FechaFin, aunque el listado de promociones sí tiene un filtro de vigencia.
- **Impacto:** pueden aplicarse descuentos vencidos/futuros o producir precios negativos con porcentaje mayor a 100 o descuento fijo excesivo.
- **Criterio de corrección:** definir tipos, límites, vigencia, prioridad entre promociones y precio mínimo en una regla compartida.
- **Comprobación propuesta:** cubrir fechas límite, promociones vencidas/futuras, superposición, 100 %, valores superiores y descuentos fijos mayores al precio.

### H27 · P2 · La representación de una venta histórica cambia con la promoción actual

- **Evidencia:** `ObtenerDetallesPaginadosPorVenta` en [DetalleVentaService](../Business/Services/Ventas/DetalleVentaService.cs) recalcula PrecioFinal usando el valor y estado actuales de `d.Promocion`, en vez de una instantánea comercial de la operación.
- **Impacto:** modificar/desactivar una promoción altera lo que se muestra de ventas anteriores; también falta definir si PrecioUnitario ya contiene el descuento antes de volver a aplicarlo.
- **Criterio de corrección:** acordar el significado de cada importe y conservar los valores aplicados al confirmar la venta.
- **Comprobación propuesta:** editar una promoción no debe cambiar el detalle económico de una venta ya confirmada.

### H28 · P2 · Las búsquedas operativas no respetan consistentemente los estados activos

- **Evidencia:** las consultas base en [ProductoRepository](../Data/Repositories/Implementations/Productos/ProductoRepository.cs) y búsquedas de venta/cotización/traslado en [ProductoService](../Business/Services/Productos/ProductoService.cs) no filtran consistentemente Producto.Activo e Inventario.Activo. `ObtenerPorIdParaClienteAsync` tampoco rechaza un producto inactivo.
- **Impacto:** productos o existencias desactivados pueden seguir ofreciéndose en rutas operativas. La política administrativa de consulta de inactivos debe distinguirse de la venta pública.
- **Criterio de corrección:** definir qué estados son vendibles/trasladables y aplicarlos también al confirmar la operación, no solo al listar.
- **Comprobación propuesta:** desactivar producto o inventario y comprobar búsquedas, detalle público y confirmación de venta/traslado.

## Reportes y consultas

### H29 · P2 · Los reportes de ventas incluyen pendientes, canceladas y renglones inactivos

- **Evidencia:** `ObtenerTopProductosMasVendidosAsync` y `ObtenerProductosMasVendidosPorMesAsync` en [ProductoService](../Business/Services/Productos/ProductoService.cs) agrupan la consulta general de detalles sin filtrar venta pagada ni detalle activo. La consulta equivalente duplicada de [ProductoRepository](../Data/Repositories/Implementations/Productos/ProductoRepository.cs) tampoco lo hace.
- **Impacto:** las cantidades «vendidas» incluyen unidades que no representan una venta comercial completada, salvo que ese sea el significado elegido explícitamente.
- **Criterio de corrección:** acordar el universo del reporte y centralizarlo para evitar dos consultas divergentes.
- **Comprobación propuesta:** contrastar el reporte con ventas pagadas, pendientes, canceladas y detalles desactivados de un conjunto conocido.

### H30 · P2 · El reporte mensual mezcla años diferentes

- **Evidencia:** `ObtenerProductosMasVendidosPorMesAsync` en [ProductoService](../Business/Services/Productos/ProductoService.cs) filtra y agrupa por `Fecha.Month`; no recibe ni agrupa el año.
- **Impacto:** enero de años distintos se suma y aparece como un único «enero», sin permitir distinguir períodos.
- **Criterio de corrección:** definir un intervalo o año requerido y agrupar por año y mes, conservando información suficiente en la respuesta.
- **Comprobación propuesta:** ventas de enero en dos años deben quedar separadas o limitarse al período solicitado.

### H31 · P2 · La paginación no valida límites y admite tamaños sin cota

- **Evidencia:** listados de [VentaService](../Business/Services/Ventas/VentaService.cs), [UsuarioService](../Business/Services/Usuarios/UsuarioService.cs), [ProductoService](../Business/Services/Productos/ProductoService.cs) y otros usan Skip/Take sin validar pageNumber/pageSize. [PagedResult](../Common/Shared/PagedResult.cs) divide entre PageSize al calcular TotalPages.
- **Impacto:** tamaños cero/negativos y páginas inválidas pueden provocar resultados incoherentes o errores; tamaños arbitrariamente grandes fuerzan consultas y respuestas costosas. No todos los ordenamientos tienen un desempate único para paginar con estabilidad.
- **Criterio de corrección:** validar límites comunes y ordenar de forma determinista.
- **Comprobación propuesta:** probar cero, negativos, valores extremos y filas con el mismo criterio de orden.

### H32 · P2 · La búsqueda de ventas exige coincidencia simultánea en nombre y serie

- **Evidencia:** `ObtenerTodos` en [VentaService](../Business/Services/Ventas/VentaService.cs) aplica dos Where consecutivos, uno para Cliente.Nombre y otro para Serie.
- **Impacto:** buscar una serie válida devuelve vacío cuando el nombre del cliente no contiene también ese texto; buscar al cliente falla si la serie no coincide.
- **Criterio de corrección:** definir si la búsqueda es por cualquiera de los campos o por filtros independientes y expresar esa semántica.
- **Comprobación propuesta:** buscar solamente por serie y solamente por nombre debe devolver los registros esperados.

### H33 · P2 · Algunas opciones de orden nunca se seleccionan y otros filtros pierden su orden

- **Evidencia:** [VentaService](../Business/Services/Ventas/VentaService.cs) evalúa `orderBy.ToLower()` contra `nombreCliente asc/desc`, con C mayúscula. [UsuarioService](../Business/Services/Usuarios/UsuarioService.cs) y [LogService](../Business/Services/Usuarios/LogService.cs) aplican otro OrderBy después de los filtros `recientes`.
- **Impacto:** ordenar ventas por cliente cae al valor por defecto; seleccionar recientes puede perder el orden temporal por el orden posterior.
- **Criterio de corrección:** normalizar opciones de forma consistente y definir precedencia entre filtro y orden.
- **Comprobación propuesta:** probar cada opción pública de orden y el resultado de recientes con los parámetros por defecto.

### H34 · P2 · La validación del inventario depende de la ruta utilizada y no contempla duplicados del lote

- **Evidencia:** [ProductoService](../Business/Services/Productos/ProductoService.cs), alta de producto, copia Stock/SucursalID de los inventarios sin las validaciones del alta de [InventarioService](../Business/Services/Productos/InventarioService.cs). Este último puede acumular dos altas para el mismo producto/sucursal si se repiten en un lote antes de guardar. Las funciones de aumentar/reducir tampoco rechazan explícitamente cantidades no positivas.
- **Impacto:** valores inválidos o duplicados llegan a persistencia por una ruta que el endpoint de inventario rechazaría. Su aceptación final depende del esquema externo.
- **Criterio de corrección:** compartir las invariantes y validar/componer el lote completo antes de guardar.
- **Comprobación propuesta:** altas de producto con stock negativo y lotes con pares duplicados deben responder de forma consistente y sin escrituras parciales.

### H35 · P2 · Carritos y cotizaciones tienen implementaciones incompletas

- **Evidencia:** [CarritoRepository](../Data/Repositories/Implementations/Carritos/CarritoRepository.cs), `ActualizarAsync`, lanza NotImplementedException; [CotizacionRepository](../Data/Repositories/Implementations/Cotizaciones/CotizacionRepository.cs), `ActualizarAsync`, solo comprueba existencia y no guarda cambios. No hay servicios/controladores de estos módulos ni registro de sus repositorios en [ServiceCollectionExtensions](../API/ServiceCollectionExtensions.cs). Las consultas individuales no incluyen los detalles y no hay lazy loading configurado.
- **Impacto:** brecha de implementación: los módulos no están disponibles como flujos completos de API, y sus métodos no cumplen el contrato aparente. No se afirma que un endpoint actual esté invocando esos métodos.
- **Criterio de corrección:** decidir el alcance funcional y completar contratos, carga de detalles, servicios, registro y rutas, o marcarlos explícitamente fuera de alcance.
- **Comprobación propuesta:** si se incluyen en el producto, cubrir alta, consulta de detalles y actualización persistida de ambos módulos.

### H36 · P2 · El esquema de PostgreSQL no es reproducible desde el repositorio

- **Evidencia:** no se encontraron migraciones ni scripts SQL de creación/versionado. [AppDbContext](../Data/AppDbContext.cs) principalmente asigna tablas; los servicios interpretan nombres de restricciones externas como `idx_usuario_nombre_usuario` y `fk_producto_categoria` que no están definidos aquí.
- **Impacto:** no se puede verificar desde el repositorio la unicidad de SKU/series/logins, pares de inventario, checks de cantidades, tipos monetarios o compatibilidad con una base nueva. Esto no demuestra que falten esas restricciones en la base existente.
- **Criterio de corrección:** obtener y versionar el esquema real y documentar su aprovisionamiento; decidir migraciones o scripts, con restricciones e índices verificables.
- **Comprobación propuesta:** levantar una base vacía, aplicar el esquema versionado y ejecutar los escenarios de integridad y relaciones.

## Respaldos y operación

### H37 · P1 · La generación del respaldo tiene una ruta ejecutable vacía

- **Evidencia:** [BackupService](../Business/Utils/BackupService.cs), `GenerarBackupAsync`, asigna `pgDumpPath = @""` y lo pasa a ProcessStartInfo.FileName.
- **Impacto:** la ruta de respaldo no puede iniciar pg_dump tal como está, aunque PostgreSQL y Supabase estén configurados.
- **Criterio de corrección:** resolver el ejecutable mediante configuración o instalación conocida y validar disponibilidad/compatibilidad.
- **Comprobación propuesta:** un entorno válido debe generar un archivo restaurable; la ausencia del ejecutable debe producir un error de configuración claro.

### H38 · P2 · La invocación de pg_dump no maneja robustamente credenciales ni conexión

- **Evidencia:** [BackupService](../Business/Utils/BackupService.cs) analiza la cadena con Split de punto y coma e igual, interpola argumentos y escribe la contraseña en StandardInput. No configura un passfile ni propaga explícitamente parámetros SSL de la cadena al proceso.
- **Impacto:** una contraseña con `=` se descarta por el parser; valores con separadores/espacios pueden interpretarse incorrectamente. Escribir a stdin no constituye una integración robusta del mecanismo de contraseña de libpq.
- **Criterio de corrección:** usar un parser de conexión, argumentos estructurados y autenticación no interactiva documentada; conservar los parámetros relevantes de conexión.
- **Comprobación propuesta:** probar contraseñas con caracteres especiales, autenticación no interactiva y una conexión que requiera SSL. Referencia: [archivo de contraseñas de PostgreSQL](https://www.postgresql.org/docs/current/libpq-pgpass.html).

### H39 · P2 · No se valida el éxito del respaldo y hay conflictos entre ejecuciones

- **Evidencia:** [BackupService](../Business/Utils/BackupService.cs) comprueba que exista el archivo, pero no ExitCode; usa nombre con precisión de segundos y Upsert=true; no tiene límite de tiempo, no dispone explícitamente Process ni consume StandardOutput. Lee además el archivo completo a `fileBytes` sin utilizar ese buffer. La limpieza solo ocurre después de una carga exitosa.
- **Impacto:** puede subir un dump parcial y reportar éxito; ejecuciones del mismo segundo pueden compartir/sobrescribir archivo local y remoto. Los fallos pueden dejar archivos y procesos/recursos sin una política de limpieza definida. `-F c` genera formato custom aunque la extensión utilizada sea .sql.
- **Criterio de corrección:** comprobar resultado del proceso y validez del archivo, identificar cada ejecución de forma única y acotar recursos/tiempo con limpieza predecible.
- **Comprobación propuesta:** simular fallo después de crear el archivo, timeout, carga fallida y dos respaldos simultáneos; verificar restauración con la herramienta apropiada. Referencia: [pg_dump](https://www.postgresql.org/docs/current/app-pgdump.html).

### H40 · P2 · No hay pruebas automatizadas ni comprobación continua versionadas

- **Evidencia:** no se encontraron proyectos/archivos de pruebas ni configuración de CI en el repositorio revisado. La compilación actual es satisfactoria, pero no ejecuta escenarios de negocio.
- **Impacto:** estados, autorización, cálculos y persistencia pueden romperse sin detección automática. No se evaluó infraestructura de CI externa al repositorio.
- **Criterio de corrección:** incorporar pruebas dirigidas a las invariantes y defectos descritos, e integrarlas a la validación habitual.
- **Comprobación propuesta:** priorizar autorización, no exposición de hashes, idempotencia, transacciones y concurrencia con PostgreSQL; no sustituir estas pruebas por una compilación.

### H41 · P2 · La compilación reporta dependencias transitivas con vulnerabilidad conocida

- **Evidencia:** la compilación de esta revisión emite NU1901 para NuGet.Packaging 6.12.1 y NuGet.Protocol 6.12.1, asociados a las dependencias del proyecto API.
- **Impacto:** hay dos paquetes afectados por un aviso de gravedad baja; no equivale a dos vulnerabilidades independientes ni demuestra explotación en la API.
- **Criterio de corrección:** identificar la cadena de dependencias, actualizar el paquete que las introduce o una versión transitiva compatible, y repetir auditoría/restauración.
- **Comprobación propuesta:** la auditoría no debe reportar el aviso tras el ajuste; verificar también que las herramientas de generación siguen funcionando. Referencia: [GHSA-g4vj-cjjj-v7hg](https://github.com/advisories/GHSA-g4vj-cjjj-v7hg).

### H42 · P2 · La configuración requerida no se valida integralmente al inicio

- **Evidencia:** [Program](../API/Program.cs) solo comprueba que Jwt:Secret no esté vacío. No valida longitud de firma, emisor/audiencia ni conexión. [BackupService](../Business/Utils/BackupService.cs) usa URL, clave, bucket y conexión como valores existentes sin validar opciones.
- **Impacto:** el proceso puede arrancar y responder Swagger con funciones esenciales sin configurar, para fallar al primer uso. No se vuelve a publicar ni auditar el contenido sensible local en este documento.
- **Criterio de corrección:** validar opciones obligatorias y distinguir los módulos habilitados de los opcionales; dejar diagnósticos claros sin exponer valores.
- **Comprobación propuesta:** retirar individualmente una opción requerida y comprobar el diagnóstico; si respaldos es opcional, su ausencia no debe impedir funciones ajenas.

### H43 · P2 · Algunas consultas llegan sin materializar hasta la serialización HTTP

- **Evidencia:** `ObtenerInventariosPorSucursal` en [InventarioService](../Business/Services/Productos/InventarioService.cs) devuelve `query.Select(...)` como IEnumerable sin materializar. Los listados de marcas de [MarcaService](../Business/Services/Productos/MarcaService.cs) siguen el mismo patrón y sus controladores retornan Ok con el resultado.
- **Impacto:** la consulta puede ejecutarse durante la serialización, fuera del try/catch del servicio y del controlador; un fallo de base de datos elude el tratamiento local y la ejecución puede ser síncrona. No se afirma que el DbContext ya esté eliminado: normalmente sigue vivo durante esa fase.
- **Criterio de corrección:** ejecutar la consulta en la capa de datos y devolver resultados materializados, con manejo de errores dentro del caso de uso.
- **Comprobación propuesta:** provocar un fallo de lectura y verificar que se procesa antes de enviar la respuesta, con el contrato de error acordado.

## Observaciones secundarias

Estas observaciones no se contabilizan como defectos funcionales independientes:

- Program registra AddControllers dos veces; esto no demuestra un fallo de ejecución.
- Hay imports sin uso, mensajes copiados de otros módulos y código comentado que dificultan el diagnóstico.
- Hangfire tiene referencias de paquete, pero no se observa configuración de servidor ni programación de trabajos; no se presupone que los respaldos automáticos sean un requisito ya implementado.
- Hay URLs de imágenes ligadas a un proyecto Supabase concreto en ClienteService y rutas diferentes entre registro normal y registro con token; conviene parametrizarlas y verificar los objetos, sin afirmar que actualmente devuelvan 404.
- Se mezclan DateTime.Now, UtcNow y fechas recibidas. Se debe definir el criterio de zona horaria y comprobar los tipos reales de PostgreSQL antes de afirmar un error de conversión.
- La API consume Data por referencia transitiva a través de Business. Puede hacerse explícita la referencia en el punto de composición si se mantiene ese uso; no es un error de compilación actual.
- ObtenerPorProductoYSucursalAsync devuelve un DTO con ID cero cuando no encuentra inventario; conviene definir si corresponde ausencia, 404 o stock cero y mantenerlo consistente.

## Orden de corrección propuesto

1. **Acceso y confidencialidad:** H06–H09 y H07 en particular; acordar los permisos antes de exponer operaciones.
2. **Integridad comercial:** H11–H21, H22, H26 y H34, respaldados por pruebas transaccionales y concurrentes.
3. **Contratos y fronteras:** H01–H05, H16, H17, H35 y H43; coordinar los cambios de contrato con sus consumidores.
4. **Catálogos y resultados:** H23–H33 y reglas históricas de H27.
5. **Operación y reproducibilidad:** H36–H42, incluyendo generación y restauración real de respaldos.
6. **Organización:** H04 y observaciones secundarias una vez acordado el alcance.

H14, H15 y H36 requieren decisiones coordinadas de persistencia; trasladar código
entre carpetas no basta para corregirlos. H40 debe acompañar la corrección de cada
defecto relevante, sin esperar a que terminen todas las demás tareas.

## Pendientes que requieren evidencia externa

- Esquema real: constraints, índices, triggers, tipos de fecha y dinero, y datos iniciales de roles.
- Contratos y consumidores del frontend, que no están en este repositorio.
- Reglas comerciales: transiciones, reserva de stock, cancelación, descuentos y numeración anual.
- Infraestructura de producción: autenticación externa, permisos, límites de tráfico, configuración y tareas programadas.
- PostgreSQL/pg_dump instalado, conectividad, bucket, permisos de Supabase y restauración de un respaldo real.

Hasta reunir esa evidencia, no se declara que existan ni que falten mecanismos
externos que puedan mitigar parte de los riesgos descritos. Los defectos de código
que no figuran como corregidos permanecen pendientes y deben abordarse uno por uno
con su validación.
