# Reportes funcionales (P09)

Implementación del 4 de diciembre de 2026. Se agregan lógica y componentes al
Dashboard existente; el rediseño de presentación queda pendiente. No se modifican
hojas de estilos ni se requieren migraciones.

## Alcance y permisos

Administrador puede consultar todas las sucursales o una específica. Gerente
consulta únicamente la sucursal de su token: omitir el filtro utiliza esa sucursal,
y solicitar otra devuelve 403. Clientes y anónimos no acceden a los reportes.
El selector del administrador incluye la opción de volver a todas; el gerente
muestra su sucursal fija. La autorización definitiva se aplica en el servidor.

Top 100 vendidos cuenta detalles activos de ventas PAGADO. Bajo stock presenta
hasta 20 inventarios activos con menos de diez unidades, indicando la sucursal.
Los empates tienen orden determinista para mantener estable la selección.

## Ventas mensuales

`GET /api/productos/reporte-mensual?anio=2026&sucursalId=1` conserva el contrato
anterior y agrega `anio` y `numeroMes` por fila. `mes` es opcional (1–12) y `anio`
acepta 1–9999, usando el año UTC actual si se omite. Solo incluye detalles activos
de ventas pagadas; no recalcula precios ni mezcla años.

La interfaz solicita explícitamente el año, ofrece los doce meses o todos para el
detalle y presenta producto/año/mes/cantidad. La gráfica SVG funcional suma las
cantidades de todos los productos en cada uno de los doce meses del año consultado,
con meses sin ventas en cero. Cambiar el mes filtra la tabla; la gráfica conserva
el contexto anual y se identifica como unidades vendidas. No representa ingresos.

## Clientes frecuentes y compras

- `GET /api/reportes/clientes-frecuentes`
- `GET /api/reportes/compras`

Ambos requieren `fechaDesde` y `fechaHasta` como `YYYY-MM-DD`. Son días inclusivos
UTC: la consulta usa desde las 00:00 del primero hasta antes de las 00:00 del día
posterior al último. Se rechazan fechas inválidas o invertidas y valores de
paginación inválidos. Admiten `sucursalId`, `pageNumber` (desde 1) y `pageSize`
(1–100), con el mismo `PagedResult` del resto de la API.

Clientes frecuentes agrupa por ID del cliente, ordena por número de compras,
luego por total comprado y por ID. Incluye nombre, compras, total comprado y
última compra. No requiere un mínimo de compras: es un ranking del período.

Compras lista ventas pagadas por fecha e ID descendentes. Incluye ID/serie de
venta, fecha, cliente, sucursal y total registrado. Acepta `clienteId` opcional,
positivo, para consultar el historial de un cliente. El enlace de cada fila abre
la consulta de venta con sus detalles. “Compras” significa compras de clientes;
el sistema no dispone de compras a proveedores.

Se excluyen pendientes y anuladas; las cuentas actualmente inactivas conservan su
historial pagado. Los importes son los totales persistidos de las ventas, sin
recalcular a precios actuales. La interfaz ofrece fechas, sucursal, cliente
opcional, paginación y estados de carga/vacío/error con reintento. Cambiar los
filtros aplicados vuelve a la primera página.

## Pendientes separados

El Dashboard se reorganizó en resumen, evolución de ventas, productos y clientes.
Se navega mediante las pestañas Rendimiento (inicial), Productos y Clientes.
Rendimiento contiene el selector de año, los cuatro indicadores y la gráfica
mensual. La sucursal permanece fuera de las pestañas como filtro compartido.
Los paneles permanecen montados al alternar para conservar sus filtros y detalles
desplegados; las pestañas permiten navegación con flechas, Inicio y Fin.
Un selector de sucursal se comparte entre todos los componentes. El año del
resumen afecta los indicadores anuales y la gráfica mensual; el ranking de
productos continúa siendo histórico y el inventario muestra existencias actuales.
Los reportes de clientes conservan sus propios rangos de fechas y paginación.

Se añadieron barras para los 10 productos más vendidos, hasta 10 registros con
menor stock y los clientes de la página consultada. Las tablas de productos,
inventario y ventas mensuales pueden desplegarse para consultar el detalle.
Los indicadores anuales se calculan con todas las filas del reporte mensual;
las alertas de inventario representan hasta 20 resultados, no un conteo global.
No se agregaron endpoints, dependencias ni migraciones.

Queda pendiente el recorrido interactivo en navegador: el control de Brave no
fue autorizado. Las pruebas de renderizado no certifican responsive ni
interacciones por clic. La distribución incluye reglas para escritorio y móvil.

Correo promocional y pagos en línea siguen pendientes de definir proveedor,
credenciales y comportamiento de negocio. P09 no simula envíos ni cobros; PAGADO
continúa siendo un estado administrativo. La creación de cuenta no equivale a
suscripción a campañas.

## Verificación

95 pruebas de backend y 76 de frontend aprobadas. Administración compila y lint
no presenta errores ni advertencias; permanece el aviso de tamaño de bundle.

Las pruebas HTTP/PostgreSQL cubren límites inclusivos, años, estados de venta,
totales históricos, cuentas inactivas, ranking, paginación, roles y sucursales.
Frontend comprueba contratos de consulta, alcance por rol, fechas, agregación y
renderizado de gráfica, tabla y errores. PostgreSQL se ejecuta en un clúster
temporal; no se modifica la base de desarrollo ni se llama a servicios externos.
