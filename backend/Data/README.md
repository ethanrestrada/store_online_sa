# Esquema y migraciones PostgreSQL

El modelo y la migración inicial están versionados en `Migrations`. Las pruebas
de integración crean bases nuevas y aplican las migraciones antes de los casos.
La API no migra ni modifica automáticamente el esquema al arrancar.

Desde la raíz, para preparar una base **nueva y vacía**:

```powershell
dotnet tool restore
$env:ConnectionStrings__DefaultConnection = 'Host=localhost;Database=storeonline;Username=postgres;Password=REEMPLAZAR'
dotnet ef database update --project Data --startup-project API
```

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
