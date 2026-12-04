# Frontends de StoreOnline

Workspace de las dos aplicaciones React + Vite y sus paquetes compartidos.
Todos los comandos de este documento se ejecutan desde `apps`.

```text
admin/             Panel administrativo
clients/           Tienda para clientes
packages/api/      Conexión RTK Query y encabezado de autenticación
packages/auth/     Lectura de token, vencimiento y limpieza de sesión
packages/ui/       Loader y comportamiento de Modal
packages/utils/    Formato de precios en quetzales
```

## Instalación

Se requiere Node.js 20.19+ de la rama 20 o Node.js 22.12+ y npm con soporte
de workspaces. Ejecutar desde la carpeta `apps`:

```sh
npm ci
```

Las dependencias y los enlaces a `@store/*` se gestionan mediante un único
`package-lock.json`. Después de cambiar dependencias, ejecutar `npm install`
desde esta misma carpeta. No instalar cada aplicación como repositorio separado.

## Desarrollo

```sh
npm run dev:admin
npm run dev:clients
```

Ejecutar cada comando en una terminal. Administración usa
`http://localhost:5173` y clientes `http://localhost:5174`.

Copiar `.env.example` a `.env` en la carpeta `apps`:

```powershell
Copy-Item .env.example .env
```

Ambas aplicaciones cargan este único archivo compartido mediante `envDir` de Vite;
no se necesitan archivos `.env` dentro de `admin` o `clients`.
Ambas aplicaciones usan `VITE_API_BASE_URL`; `VITE_API_URL` sigue disponible
como alternativa para la configuración anterior de clientes. Si se definen
ambas variables, tiene prioridad `VITE_API_BASE_URL`. El valor predeterminado
es `https://localhost:7290/api`.

Completar también `VITE_SUPABASE_URL` y `VITE_SUPABASE_ANON_KEY` en `apps/.env`
para la carga de imágenes de administración. Reiniciar los servidores de
desarrollo después de cambiar las variables. Las variantes por entorno de Vite,
como `.env.production`, también se ubican en `apps` y se comparten entre ambas aplicaciones.
Las variables `VITE_*` son públicas en la compilación; usar únicamente claves
destinadas al navegador, nunca secretos de servidor.

## Verificación

```sh
npm test
npm run lint:shared
npm run lint
npm run build
```

Las pruebas comprueban el vencimiento y limpieza de sesión, la conservación
del carrito y el formato monetario. `lint` comprueba los paquetes compartidos
y ambas aplicaciones. El código existente conserva advertencias de dependencias
de hooks en clientes; se pueden revisar por separado de la migración.

## Compilación y despliegue

```sh
npm run build:admin
npm run build:clients
```

Configurar la raíz del proyecto del proveedor de despliegue en `apps`, instalar con `npm ci` y ejecutar el comando de la aplicación.
Publicar `admin/dist` o `clients/dist`, respectivamente. Cada frontend
puede desplegarse por separado y necesita redirección de rutas SPA a `index.html`.
Los paquetes compartidos se incorporan a las compilaciones mediante Vite y
no requieren publicación en npm ni servidor propio.

`npm run preview:admin` y `npm run preview:clients` permiten inspeccionar las
compilaciones locales en los puertos 4173 y 4174.

## Código compartido

Los endpoints y reglas de negocio específicos siguen en cada aplicación.
El catálogo conserva navegación pública y administración sigue requiriendo
sesión. El backend valida la autenticidad de los tokens y los permisos.
Los estilos de los modales permanecen en cada aplicación para conservar su
presentación. Los componentes locales reexportan los compartidos para mantener
los imports existentes.

## Migración de repositorios

Las antiguas carpetas `frontend-admin` y `frontend-clients` están ahora en
`admin` y `clients`. Sus metadatos Git originales y sus lockfiles se
conservaron localmente en `.legacy-git/`, ignorada por el repositorio principal.
El código de ambas aplicaciones se gestiona desde el Git de la raíz del repositorio. Esta
migración conserva los historiales locales como respaldo; no los incorpora
al historial del repositorio principal.

El backend conserva su estructura en `../backend/`; consultar sus documentos
para configurar y ejecutar la API.
