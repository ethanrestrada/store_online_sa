# StoreOnline

> Sistema web para la venta de productos tecnológicos y la administración de una
> cadena de tiendas, con una API en **ASP.NET Core 10**, arquitectura en capas,
> persistencia con **Entity Framework Core y PostgreSQL**, autenticación **JWT** e
> interfaces en **React 19 y Vite 7**. Integra una tienda para clientes y un panel
> administrativo para el personal. Caso de estudio: **Store Online S.A.**

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![React](https://img.shields.io/badge/React-19-61DAFB?logo=react&logoColor=black)
![Vite](https://img.shields.io/badge/Vite-7-646CFF?logo=vite&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Database-4169E1?logo=postgresql&logoColor=white)
![Redux Toolkit](https://img.shields.io/badge/Redux_Toolkit-State-764ABC?logo=redux&logoColor=white)
![Supabase](https://img.shields.io/badge/Supabase-Storage-3FCF8E?logo=supabase&logoColor=white)

El proyecto se desarrolla en el contexto del curso de **Programación Web de la
Universidad Mesoamericana**, a partir del caso de la empresa **Store Online S.A.**
descrito en el documento *Proyecto Final PrograWeb.pdf*. El negocio comercializa
laptops, computadoras de escritorio, cámaras, relojes inteligentes, celulares y
otros artículos de tecnología.

## Objetivo y contexto

El sistema busca centralizar las existencias por sucursal, facilitar los traslados
de productos entre tiendas y permitir que los clientes consulten precios,
disponibilidad y promociones antes de realizar una compra.

El caso académico contempla seis sucursales en Guatemala:

| Ubicación | Centro comercial |
| --- | --- |
| Chimaltenango | Pradera Chimaltenango |
| Escuintla | Pradera Escuintla |
| Mazatenango | Las Américas |
| Coatepeque | La Trinidad |
| Quetzaltenango | Pradera Xela |
| Ciudad de Guatemala | Miraflores |

Estas ubicaciones forman parte del enunciado; la base de datos de cada instalación
debe configurarse con las sucursales que se utilizarán.

## Alcance solicitado en el proyecto

| Módulo | Requisitos del enunciado |
| --- | --- |
| Inventario | Registrar la ubicación y las existencias de los productos en cada tienda. |
| Traslados | Enviar productos entre sucursales para atender la disponibilidad de inventario. |
| Tienda en línea | Ofrecer una página pública independiente de la administración y un carrito de compras. |
| Cotizaciones | Consultar precios y disponibilidad por tienda sin descontar existencias; permitir el registro de clientes por correo para recibir promociones. |
| Usuarios | Gestionar productos, fotografías, precios, usuarios y permisos mediante perfiles de administrador y gerente. |
| Reportes | Consultar el top 100 de productos vendidos, el top 20 con menos de 10 unidades, ventas mensuales con gráfica y detalle de producto/mes/cantidad, clientes frecuentes y compras por rango de fechas. Los reportes indicados deben contemplar el alcance por sucursal y general. |
| Auditoría y respaldos | Registrar quién modifica las facturas y cuándo, con alcance por sucursal y general; disponer de respaldos automáticos. |

El documento también solicita una interfaz amigable y responsiva, documentación
del código y las pantallas, una demostración del sistema y su despliegue en un
servicio de hosting, VPS o nube. Estos requisitos describen el objetivo académico;
no constituyen una certificación de cumplimiento de la versión actual.

## Implementación actual

### Tienda para clientes

- Catálogo con búsqueda y filtros por categoría, marca y precio.
- Consulta de productos, promociones y existencias por sucursal.
- Registro, inicio de sesión y consulta de la cuenta del cliente.
- Carrito con cantidades y selección de sucursal, persistido localmente en el navegador.
- Envío de una solicitud de venta a la tienda. El flujo actual no integra una pasarela de pago en línea.
- Consulta de cotizaciones con precios y disponibilidad sin mover inventario.

### Panel administrativo

- Gestión de productos, marcas, clientes, promociones y usuarios.
- Formularios de productos con imágenes almacenadas en Supabase Storage.
- Gestión de ventas y traslados entre sucursales.
- Dashboard con productos más vendidos, existencias bajas, detalle/gráfica mensual por año, clientes frecuentes y compras por rango de fechas.
- Consulta de logs y ejecución manual de respaldos cuando la función está habilitada.

### API y reglas de negocio

- Persistencia de productos, inventarios, sucursales, ventas, traslados, clientes y usuarios en PostgreSQL.
- API de carritos y cotizaciones persistentes, adicional al carrito local utilizado por el frontend.
- Cálculo de precios, descuentos y totales en el servidor.
- Movimientos de inventario vinculados a los estados de ventas y traslados.
- Transacciones para operaciones compuestas, validación de cantidades y controles de acceso por actor y sucursal.
- Autenticación JWT, contraseñas protegidas con BCrypt y registro de operaciones.
- Exportación de respaldos PostgreSQL mediante `pg_dump` y almacenamiento en Supabase, si se configura.

### Aspectos por completar o alinear con el enunciado

Carrito y cotizaciones están integrados con la API persistente. Los reportes de
clientes frecuentes, compras por fechas y la gráfica mensual cuentan con lógica
y componentes; quedan pendientes su rediseño y los recorridos interactivos. El
registro por correo existe, pero el envío de promociones y el cobro en línea
requieren definir integraciones. Ver [reportes](docs/reportes.md).

Los respaldos están deshabilitados por defecto. Admiten ejecución manual y
programación por intervalo configurable mediante un servicio de fondo de la API;
consulta la [configuración de respaldos](backend/API/README.md#respaldos). La distribución de permisos también requiere alineación:
el enunciado asigna al gerente las capacidades superiores, mientras que la API
actual reserva usuarios, sucursales y respaldos al administrador.

## Tecnologías utilizadas

Las versiones principales corresponden a los manifiestos del repositorio. Las
versiones exactas de las dependencias JavaScript se fijan en `apps/package-lock.json`.

| Área | Tecnologías | Uso |
| --- | --- | --- |
| Interfaces | React 19, JavaScript con JSX, HTML y CSS | Componentes y estilos de las dos aplicaciones. |
| Desarrollo frontend | Vite 7 | Servidores de desarrollo y compilaciones de producción. |
| Navegación | React Router 7 | Rutas públicas, navegación y rutas del panel administrativo. |
| Estado y consultas | Redux Toolkit 2, RTK Query y React Redux | Estado del carrito y la sucursal, consultas y mutaciones a la API. |
| Recursos visuales | Font Awesome y Swiper 12 | Iconos y carruseles de productos. |
| Organización frontend | npm workspaces y paquetes `@store/*` | Dependencias compartidas y reutilización entre administración y clientes. |
| Backend | C# y ASP.NET Core sobre .NET 10 | API HTTP, servicios, autenticación y autorización. |
| Acceso a datos | Entity Framework Core 10 y Npgsql | Consultas, persistencia y migraciones sobre PostgreSQL. |
| Seguridad | JWT Bearer, BCrypt.Net-Next y jwt-decode | Autenticación del servidor, hash de contraseñas y lectura del token en el navegador. |
| Archivos y respaldos | Supabase Storage, SDK de Supabase y herramientas PostgreSQL `pg_dump`/`pg_restore` | Imágenes y almacenamiento, exportación y restauración de respaldos. |
| Documentación de API | Swagger/OpenAPI con Swashbuckle | Exploración de endpoints en desarrollo. |
| Calidad | ESLint, Node.js Test Runner, xUnit, Moq y ASP.NET Core MVC Testing | Análisis estático, pruebas unitarias y pruebas de API e integración. |
| Integración continua | Git y GitHub Actions | Versionado, compilaciones y verificaciones automáticas. |

## Estructura del repositorio

```text
source/
├── backend/
│   ├── API/             # Endpoints, seguridad y configuración de servicios
│   ├── Business/        # Casos de uso y reglas de negocio
│   ├── Data/            # EF Core, consultas, repositorios y migraciones
│   ├── Entities/        # Modelo de datos
│   ├── Common/          # DTO, contratos y utilidades compartidas
│   ├── Tests/           # Pruebas del backend
│   └── StoreOnline.sln
├── apps/
│   ├── admin/           # Panel administrativo
│   ├── clients/         # Tienda pública
│   ├── packages/
│   │   ├── api/         # Conexión HTTP compartida
│   │   ├── auth/        # Manejo de sesión del navegador
│   │   ├── ui/          # Componentes visuales comunes
│   │   └── utils/       # Utilidades, incluido el formato monetario GTQ
│   ├── package.json
│   └── package-lock.json
└── .github/workflows/   # Integración continua
```

Las dos aplicaciones frontend se ejecutan y despliegan de forma independiente.
Comparten paquetes dentro de `apps`, donde se concentra toda la configuración de
npm y React. Ambas consumen la misma API.

El backend separa la recepción de solicitudes HTTP, los casos de uso y el acceso
a datos. Los contratos compartidos se agrupan en `Common` y la configuración de
dependencias se realiza en `API`.

## Requisitos de desarrollo

- SDK de .NET 10, conforme a `backend/global.json`.
- PostgreSQL y una base de datos configurada para el proyecto.
- Node.js 20.19+ de la rama 20, o 22.12+, y npm con soporte de workspaces.
- Un proyecto de Supabase y los buckets/permisos correspondientes para usar imágenes o respaldos.
- Herramientas `pg_dump` y `pg_restore` compatibles con el servidor PostgreSQL si se utilizarán respaldos.

## Configuración y ejecución local

### Backend

Desde la raíz del repositorio, crear el archivo local si todavía no existe:

```powershell
cd backend
Copy-Item API/appsettings.Development.example.json API/appsettings.Development.json
```

Completar `ConnectionStrings:DefaultConnection`, `Jwt:Secret`, `Jwt:Issuer` y
`Jwt:Audience`. La clave JWT debe ser aleatoria y tener al menos 32 bytes.
Los respaldos son opcionales: su configuración y los permisos necesarios se
describen en la [documentación de la API](backend/API/README.md).

Para preparar una base nueva, seguir las [instrucciones de migraciones](backend/Data/README.md)
desde `backend`. La API no aplica migraciones al arrancar. Una base con tablas
existentes requiere revisar su esquema antes de aplicar la migración inicial.

Ejecutar desde `backend`:

```powershell
dotnet restore StoreOnline.sln
dotnet run --project API/API.csproj --launch-profile https
```

El perfil `https` publica la API en `https://localhost:7108` y Swagger en
`https://localhost:7108/swagger`. El primer administrador debe aprovisionarse
en la base de datos; el alta de empleados no es pública.

### Frontends

En otra terminal, desde la raíz del repositorio:

```sh
cd apps
npm ci
```

Ambas aplicaciones utilizan un único archivo `apps/.env`. Si todavía no existe,
crearlo desde `apps`:

```powershell
Copy-Item .env.example .env
```

Configurar la URL para que coincida con el perfil del backend elegido:

```dotenv
VITE_API_BASE_URL=https://localhost:7108/api
```

La plantilla utiliza el puerto `7290`, correspondiente al otro perfil de
lanzamiento; ajustar el valor si se usa `https`. La variable anterior de clientes,
`VITE_API_URL`, sigue admitiéndose como alternativa. Completar también
`VITE_SUPABASE_URL` y `VITE_SUPABASE_ANON_KEY` en el mismo `apps/.env` para
cargar imágenes desde administración. Reiniciar los servidores de desarrollo
después de cambiar las variables.

Desde `apps`, ejecutar cada aplicación en una terminal:

```sh
npm run dev:admin
# En otra terminal, desde apps:
npm run dev:clients
```

| Servicio | Dirección local |
| --- | --- |
| Administración | http://localhost:5173 |
| Tienda para clientes | http://localhost:5174 |
| API con el perfil `https` | https://localhost:7108/api |
| Swagger en desarrollo | https://localhost:7108/swagger |

Los archivos `.env` y `appsettings.Development.json` son configuración local y
están excluidos de Git. Las variables `VITE_*` se incluyen en el código del
navegador; las credenciales privadas del servidor deben permanecer en el backend.

## Verificación y compilación

Desde `apps`:

```sh
npm test
npm run lint
npm run build
```

También se puede compilar por separado con `npm run build:admin` y
`npm run build:clients`. Los resultados se generan en `apps/admin/dist` y
`apps/clients/dist`.

Desde `backend`:

```powershell
dotnet test StoreOnline.sln --configuration Release
```

Las pruebas de integración con PostgreSQL real requieren configuración adicional;
consultar la [guía de validación del backend](backend/API/README.md#validación).
GitHub Actions incluye un trabajo de backend con PostgreSQL y otro de frontend
que instala dependencias, ejecuta pruebas, analiza el código y compila ambas aplicaciones.

## Despliegue y documentación

Para publicar un frontend, configurar `apps` como directorio de trabajo, instalar
con `npm ci`, compilar la aplicación elegida y publicar su carpeta `dist`. El
servidor debe redirigir las rutas de la SPA a `index.html`.

La API requiere un servicio compatible con .NET 10, acceso a PostgreSQL y la
configuración de producción. Ajustar la URL de la API de los frontends y los
orígenes CORS del backend al dominio de cada despliegue.

- [Frontends: comandos, paquetes compartidos y despliegue](apps/README.md).
- [API: configuración, permisos, reglas de negocio y respaldos](backend/API/README.md).
- [Base de datos: esquema y migraciones](backend/Data/README.md).
