# Panel administrativo

Aplicación React + Vite del monorepo StoreOnline.

Desde la carpeta `apps`:

```sh
npm ci
npm run dev:admin
npm run build:admin
npm run preview:admin
```

Copiar `apps/.env.example` a `apps/.env` para configurar la API y Supabase.
El archivo de entorno se comparte con la tienda para clientes.
Los paquetes compartidos están en `../packages`.
Consultar [la documentación del monorepo](../README.md) para instalación,
configuración, verificación y despliegue.
