# Esquema y migraciones PostgreSQL

El modelo y la migración inicial están versionados en `Migrations`. Las pruebas
de integración crean bases nuevas y aplican las migraciones antes de los casos.
La API no migra ni modifica automáticamente el esquema al arrancar.

La fábrica de diseño está en `API` y carga `API/appsettings.json` y
`API/appsettings.Development.json` por defecto. Configura allí
`ConnectionStrings:DefaultConnection`, igual que para ejecutar la API.
`ConnectionStrings__DefaultConnection` puede sobrescribir ese valor y los
argumentos de configuración tienen la prioridad más alta. Si falta la conexión,
se informa qué configurar; no se utiliza una base ficticia.

Desde `backend`, para preparar una base **nueva y vacía**:

```powershell
dotnet tool restore
dotnet ef database update --project Data --startup-project API
```

La selección del entorno respeta `DOTNET_ENVIRONMENT` y, en su ausencia,
`ASPNETCORE_ENVIRONMENT`. Para elegirlo explícitamente:

```powershell
dotnet ef database update --project Data --startup-project API -- --environment Production
```

Los archivos se buscan en el proyecto `API`, independientemente de que el comando
se ejecute desde `backend`, `Data` o la raíz del repositorio; los argumentos
`--project` y `--startup-project` deben ser relativos a la carpeta de ejecución.
También se admite `-- --content-root <ruta-absoluta-de-API>` para indicar su ubicación.

Para revisar primero el SQL generado:

```powershell
dotnet ef migrations script --idempotent --project Data --startup-project API
```

Para una base existente, primero compara tablas, columnas, relaciones, tipos e
índices con el modelo. **No ejecutes InitialCreate sobre tablas existentes.** Debe
planificarse su baseline de migraciones con ese esquema real. El script
`Sql/20261203_existing_database_indexes.sql` prepara únicamente los índices de
integridad añadidos en esta corrección; falla y revierte si hay duplicados, sin
borrar datos. Requiere revisión y un respaldo antes de aplicarlo.

Las series definitivas usan el ID asignado por PostgreSQL:
`VTA-{año de fecha}-{VentaID:D6}` y `TRSLD-{año de solicitud}-{TrasladoID:D6}`.
El contador no se reinicia anualmente y puede tener saltos por rollback. Las rutas
GET de serie muestran `...-AUTOMATICA`; no reservan números. Las fechas recibidas
sin zona horaria se interpretan como UTC.

Carritos y cotizaciones cuentan con servicios y API, consulta de detalles y
actualización persistida dentro de transacciones serializables. H35 utiliza las
tablas existentes, sin cambios de esquema ni migraciones nuevas. Los permisos,
precios y estados se documentan en [H35](../docs/h35-carritos-y-cotizaciones.md).
Estas operaciones no reservan ni mueven inventario.

Los pedidos del cliente agregan las tablas `pedido` y `detalle_pedido` mediante
la migración `20261204063352_CustomerOrders`. Requieren aplicar esa migración al
entorno de destino después de revisar su historial. El contrato, la idempotencia
y la conversión en venta se documentan en [pedidos de clientes](../../docs/pedidos-de-clientes.md).
Las pruebas usan PostgreSQL temporal. El 4 de diciembre de 2026 se aplicó también
a la base local `localhost:5432/store_online`, tras reconciliar su esquema previo
con EF. Esa base tenía tablas existentes y el historial de migraciones vacío.

### Baseline de la base local existente

El script [20261204_baseline_existing_database.sql](Sql/20261204_baseline_existing_database.sql)
se preparó para el esquema local auditado, no como actualización universal.
Comprueba que el historial esté vacío y que las columnas requeridas no tengan
nulos. Amplía varchar a text, convierte fechas de promoción a medianoche UTC,
establece NOT NULL sobre datos ya válidos, normaliza nombres de restricciones y
crea índices de la migración inicial. Conserva las tablas y restricciones
adicionales del esquema anterior y sus reglas de borrado referencial.

Solo después registra `InitialCreate`; EF aplica realmente `IntegrityConstraints`,
`CatalogueNameConstraints` y `CustomerOrders`. No se marcaron estas tres como
aplicadas sin ejecutarlas. El baseline completo es transaccional y no elimina filas.

Se creó un respaldo local y se restauró en un clúster temporal para probar el
script y las cuatro migraciones, verificando las 20 tablas originales. Después
se creó otro respaldo antes de aplicar en desarrollo. Ambos están en la carpeta
local `Temp/DatabaseAudit`, excluida de Git. La consulta posterior de migraciones
confirmó que no quedan pendientes. No se modificó Supabase.

No repitas el baseline en esta base: ya está registrado y su protección rechazará
un historial no vacío. En otros entornos hay que auditar el esquema y sus datos
antes de usarlo; no basta con insertar filas manualmente en el historial.

### Compatibilidad de carritos con el esquema anterior

La migración `20261204155024_AllowBranchlessLegacyCarts` corrige el error PostgreSQL
23502 al insertar un carrito en bases antiguas que conservan
`carrito.sucursal_id NOT NULL`. El carrito pertenece al cliente; la sucursal se
selecciona al crear la cotización o el pedido. Si la columna existe, la migración
retira únicamente su restricción NOT NULL y conserva valores, índices y claves
foráneas. En bases nuevas, donde no existe esa columna, no modifica el esquema.

Aplica las migraciones pendientes con `dotnet ef database update --project Data
--startup-project API` desde `backend`, después de respaldar la base de destino.
No se debe repetir el baseline. El rollback de esta migración no restaura NOT NULL,
porque los carritos creados después de la corrección pueden no tener sucursal.
