# StoreOnline API (.NET 10)

## Arquitectura

`API` resuelve HTTP, autenticación, permisos y composición de dependencias.
`Business` contiene casos de uso y reglas. `Data` ejecuta consultas, persistencia,
transacciones y exportación PostgreSQL. `Entities` modela los datos y `Common`
contiene los contratos y utilidades compartidos. Business no utiliza los SDK de
Entity Framework, Npgsql o Supabase; esa frontera tiene una prueba automática.
Los DTO antes duplicados se consolidaron bajo `Common.DTOs` y la paginación bajo
`Common.Shared`. Los consumidores C# deben actualizar esos namespaces.

## Desarrollo

Desde la raíz, si todavía no existe la configuración local:

```powershell
Copy-Item API/appsettings.Development.example.json API/appsettings.Development.json
```

Completa la conexión PostgreSQL y `Jwt:Secret`, `Jwt:Issuer`, `Jwt:Audience`. La
clave de firma debe ser aleatoria y tener al menos 32 bytes. Esas opciones se
validan al arrancar; validar el formato no implica que se haya probado conectividad.
Los perfiles de lanzamiento seleccionan Development y .NET carga el archivo local
sobre `appsettings.json`. Las variables de entorno y argumentos tienen prioridad.

```powershell
dotnet run --project API/API.csproj --launch-profile https
```

El archivo local está excluido de Git y publicación. La plantilla tampoco se
publica. En otros entornos usa configuración del despliegue, por ejemplo
`ConnectionStrings__DefaultConnection`, `Jwt__Secret`, `Jwt__Issuer` y
`Jwt__Audience`. Para preparar una base nueva o revisar una existente, consulta
[las instrucciones de Data](../Data/README.md). La API no aplica migraciones al
arrancar y esta corrección no modificó la base configurada del usuario.

## Permisos

| Actor           | Acceso                                                                                                                                                              |
| --------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Anónimo         | Login, registro de clientes y las consultas de catálogo marcadas AllowAnonymous.                                                                                    |
| Cliente         | Su propio perfil, carrito y cotizaciones.                                                                                                                           |
| Empleado activo | Ventas, inventarios, logs y reportes de su sucursal. Clientes y catálogo se comparten entre sucursales. Puede consultar traslados en los que participa su sucursal. |
| Gerente         | Además, modifica productos, marcas, categorías y promociones.                                                                                                       |
| Administrador   | Administración de usuarios, sucursales y respaldos; acceso entre sucursales.                                                                                        |

Los roles usan el nombre normalizado de la base (`administrador`, `gerente`), no
IDs fijos. El primer administrador debe aprovisionarse en la base; el alta de
usuarios no es pública. Cada JWT contiene ID, tipo de actor y, para empleados,
rol y sucursal. Se compara con la cuenta actual en cada petición: una cuenta
inactiva/eliminada o un cambio de nombre, rol o sucursal invalidan su uso. Los
JWT antiguos requieren nuevo login. No hay revocación permanente: reactivar una
cuenta puede permitir un token anterior vigente, y cambiar contraseña no cierra
por sí solo todos los tokens existentes.

UsuarioID enviado en ventas/traslados no establece la autoría: se usa el empleado
autenticado y los logs registran al actor de cada cambio. Los documentos y renglones
se autorizan usando su sucursal persistida. Un empleado no puede redirigir un pago
ni una recepción alterando SucursalID en el cuerpo. Los destinos de traslado se
obtienen del documento. El envío corresponde al origen y la recepción al destino.

Los logins admiten 10 solicitudes por minuto e IP, por instancia; se devuelve 429
al superar el límite. Detrás de un proxy hay que configurar únicamente proxies
confiables antes de usar cabeceras de IP. No se aceptan indiscriminadamente headers
de origen y no se presupone un contador distribuido entre instancias.

## Reglas de ventas y traslados

- Los precios, descuentos, subtotales y total se calculan en el servidor, incluyendo
  al confirmar el pago. Se ignoran los importes recibidos del cliente. El precio
  unitario se redondea a dos decimales, alejando del cero en los empates.
- Las promociones respetan los instantes UTC de inicio/fin; el porcentaje está
  entre 0 y 100 (excluido 0), y el descuento fijo no produce precios negativos.
  Se conserva el criterio de prioridad por ID más reciente entre promociones válidas.
- Las ventas siguen PENDIENTE -> PAGADO -> CANCELADO o PENDIENTE -> CANCELADO.
  PAGADO descuenta; cancelar una pagada devuelve stock. Repetir el estado no repite
  movimientos. No se reabren canceladas ni se editan renglones de ventas pagadas.
- El PUT de detalles requiere `DetalleVentaID` y `VentaID`; comprueba pertenencia,
  cantidades positivas y recalcula cabecera. Los importes guardados permanecen al
  consultar el histórico. El descuento histórico se expresa como importe FIJO
  aplicado, calculado con PrecioOriginal y PrecioUnitario almacenados, sin consultar
  el valor actual de la promoción. Datos antiguos sin precio original requieren revisión.
- Los traslados siguen SOLICITADO -> ENVIADO -> RECIBIDO. Enviar descuenta del
  origen; recibir acredita al destino. ANULADO es terminal; anular uno enviado
  representa la devolución al origen, sin acreditar al destino. No se anulan
  recibidos con este flujo. Un retorno después de recibir requiere otra operación.
- Las operaciones compuestas usan transacciones serializables, con hasta ocho
  intentos por conflictos de serialización/deadlock y espera exponencial limitada
  con variación aleatoria. Cada intento libera la transacción anterior y limpia
  el seguimiento de EF; las lecturas y reglas se repiten completas. Un fallo de
  commit conserva su excepción original. No se reintenta un error comercial de
  falta de stock ni un resultado de commit incierto por un error de conexión.
- Las series se asignan al guardar usando el ID de PostgreSQL; no reinician el
  contador cada año. Los GET de serie muestran ...-AUTOMATICA y no reservan números.
- Fechas sin zona se interpretan como UTC. El reporte mensual acepta `anio` y `mes`;
  si falta el año usa el actual UTC. Reportes de vendidos incluyen solo ventas
  pagadas y detalles activos. La paginación admite tamaños de 1 a 100.

Los errores se traducen una sola vez: 400 validación, 401 autenticación, 403 permiso,
404 ausencia, 409 conflicto, 503 función deshabilitada y 500 fallo interno. Las
trazas internas se registran en el servidor y no se devuelven al cliente.

## Respaldos

Son opcionales y están deshabilitados por defecto. Para habilitarlos, configura en
el archivo local o el despliegue:

```json
"Backup": {
  "Enabled": true,
  "PgDumpPath": "pg_dump",
  "TimeoutSeconds": 120,
  "Schedule": {
    "Enabled": false,
    "IntervalMinutes": 1440
  }
}
```

También requiere `Supabase:Url`, `Supabase:ApiKey` y `Supabase:Bucket`; se validan
al arrancar cuando se habilita la función. Usa un bucket privado y credenciales de
servidor. `pg_dump` debe estar en PATH o indicarse su ruta absoluta y ser compatible
con el servidor PostgreSQL. El proceso usa un archivo temporal de contraseña,
argumentos estructurados y límite de tiempo. No sube dumps fallidos o vacíos.

El archivo es formato custom `.backup`, se restaura con `pg_restore`, tiene nombre
único y no sobrescribe otro objeto. La exportación está en Data, la coordinación en
Business y el adaptador Supabase en API. Los temporales de cada ejecución se
eliminan al terminar. Las pruebas verifican exportación y restauración real; no
suben archivos al proyecto Supabase del usuario.

`POST /api/backup/ejecutar` está reservado al administrador y devuelve un objeto
JSON con `mensaje` después de completar exportación y almacenamiento. Si hay otro
respaldo en este proceso devuelve 409; si está deshabilitado o supera el tiempo
límite devuelve 503. La cancelación HTTP se transmite al exportador y a la subida.

Para programar, habilita también `Backup:Schedule:Enabled`. `IntervalMinutes`
admite 1–43200 y usa 1440 por defecto. Un servicio de fondo espera ese intervalo
desde el arranque y después de cada ejecución; registra éxito/fallo y continúa en
el siguiente intervalo. No ejecuta inmediatamente al iniciar ni acumula trabajos
perdidos. Requiere que la API esté activa y reinicia el intervalo al reiniciar.
El bloqueo es por proceso: en un despliegue con réplicas, habilita la programación
en una sola instancia. No es un planificador distribuido ni persistente.

Las dos opciones están desactivadas por defecto. La configuración se lee al
arrancar; reinicia la API tras modificarla. No se registra una tarea en Hangfire;
se utiliza el servicio de fondo de ASP.NET Core sin nuevas dependencias.

## Validación

```powershell
dotnet test StoreOnline.sln --configuration Release
```

Para incluir PostgreSQL real en Windows, usando las herramientas ya instaladas:

```powershell
$env:STOREONLINE_POSTGRES_TESTS = '1'
$env:STOREONLINE_PG_BIN = 'D:/Apps/PostgreSQL/bin'
dotnet test StoreOnline.sln --configuration Release
```

Las pruebas crean un clúster temporal en un puerto loopback libre y bases nuevas,
aplican las migraciones, prueban los casos y lo detienen/eliminan. No usan tu
conexión de desarrollo ni Supabase. Sin la variable, los casos PostgreSQL se omiten
explícitamente. En Linux, indica el directorio de herramientas mediante pg_config.
El flujo de GitHub Actions restaura con auditoría y ejecuta también estos casos.

## Carritos y cotizaciones (H35)

`/api/Carritos/actual` permite al cliente consultar, reemplazar y vaciar su carrito;
`/api/Carritos/actual/productos/{productoId}` permite fijar cantidades o retirar productos.
`/api/Cotizaciones` permite crear, listar, consultar y editar borradores. También
incluye POST `desde-carrito` y PATCH `{id}/estado`. Solo empleados autorizados emiten;
el cliente opera sus cotizaciones y los empleados las de su sucursal.

Los precios se calculan en el servidor y se congelan al emitir. Cotizar no reserva
stock ni genera ventas. Contratos, permisos, transiciones y ejemplos están en
[H35](../docs/h35-carritos-y-cotizaciones.md). El seguimiento está en
[hallazgos](../docs/revision-arquitectura-y-hallazgos.md). La carpeta docs permanece
excluida de Git por la configuración actual del repositorio.
