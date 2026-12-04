-- Baseline for the audited legacy database. Review before applying.
-- Widen string columns, normalize promotion dates to UTC midnight and enforce existing non-null data.
-- Preserve additional legacy tables, constraints, and foreign-key delete actions.
BEGIN;
SET LOCAL lock_timeout = '10s';
SET LOCAL statement_timeout = '120s';
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "__EFMigrationsHistory") THEN RAISE EXCEPTION 'Expected an empty migration history'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "categoria_producto" WHERE "categoria_producto_id" IS NULL) THEN RAISE EXCEPTION 'Null data in categoria_producto.categoria_producto_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "categoria_producto" WHERE "nombre" IS NULL) THEN RAISE EXCEPTION 'Null data in categoria_producto.nombre'; END IF; END $$;
ALTER TABLE "categoria_producto" ALTER COLUMN "nombre" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "categoria_producto" WHERE "activo" IS NULL) THEN RAISE EXCEPTION 'Null data in categoria_producto.activo'; END IF; END $$;
ALTER TABLE "categoria_producto" RENAME CONSTRAINT "categoria_producto_pkey" TO "pk_categoria_producto";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cliente" WHERE "cliente_id" IS NULL) THEN RAISE EXCEPTION 'Null data in cliente.cliente_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cliente" WHERE "nombre" IS NULL) THEN RAISE EXCEPTION 'Null data in cliente.nombre'; END IF; END $$;
ALTER TABLE "cliente" ALTER COLUMN "nombre" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cliente" WHERE "email" IS NULL) THEN RAISE EXCEPTION 'Null data in cliente.email'; END IF; END $$;
ALTER TABLE "cliente" ALTER COLUMN "email" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cliente" WHERE "telefono" IS NULL) THEN RAISE EXCEPTION 'Null data in cliente.telefono'; END IF; END $$;
ALTER TABLE "cliente" ALTER COLUMN "telefono" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cliente" WHERE "direccion" IS NULL) THEN RAISE EXCEPTION 'Null data in cliente.direccion'; END IF; END $$;
ALTER TABLE "cliente" ALTER COLUMN "direccion" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cliente" WHERE "imagen_url" IS NULL) THEN RAISE EXCEPTION 'Null data in cliente.imagen_url'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cliente" WHERE "nombre_usuario" IS NULL) THEN RAISE EXCEPTION 'Null data in cliente.nombre_usuario'; END IF; END $$;
ALTER TABLE "cliente" ALTER COLUMN "nombre_usuario" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cliente" WHERE "contrasena" IS NULL) THEN RAISE EXCEPTION 'Null data in cliente.contrasena'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cliente" WHERE "fecha_registro" IS NULL) THEN RAISE EXCEPTION 'Null data in cliente.fecha_registro'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cliente" WHERE "activo" IS NULL) THEN RAISE EXCEPTION 'Null data in cliente.activo'; END IF; END $$;
ALTER TABLE "cliente" RENAME CONSTRAINT "cliente_pkey" TO "pk_cliente";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "marca" WHERE "marca_id" IS NULL) THEN RAISE EXCEPTION 'Null data in marca.marca_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "marca" WHERE "nombre" IS NULL) THEN RAISE EXCEPTION 'Null data in marca.nombre'; END IF; END $$;
ALTER TABLE "marca" ALTER COLUMN "nombre" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "marca" WHERE "activo" IS NULL) THEN RAISE EXCEPTION 'Null data in marca.activo'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "marca" WHERE "imagen_url" IS NULL) THEN RAISE EXCEPTION 'Null data in marca.imagen_url'; END IF; END $$;
ALTER TABLE "marca" RENAME CONSTRAINT "marca_pkey" TO "pk_marca";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "promocion" WHERE "promocion_id" IS NULL) THEN RAISE EXCEPTION 'Null data in promocion.promocion_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "promocion" WHERE "nombre" IS NULL) THEN RAISE EXCEPTION 'Null data in promocion.nombre'; END IF; END $$;
ALTER TABLE "promocion" ALTER COLUMN "nombre" TYPE text;
ALTER TABLE "promocion" ALTER COLUMN "nombre" SET NOT NULL;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "promocion" WHERE "tipo_descuento" IS NULL) THEN RAISE EXCEPTION 'Null data in promocion.tipo_descuento'; END IF; END $$;
ALTER TABLE "promocion" ALTER COLUMN "tipo_descuento" TYPE text;
ALTER TABLE "promocion" ALTER COLUMN "tipo_descuento" SET NOT NULL;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "promocion" WHERE "valor_descuento" IS NULL) THEN RAISE EXCEPTION 'Null data in promocion.valor_descuento'; END IF; END $$;
ALTER TABLE "promocion" ALTER COLUMN "valor_descuento" SET NOT NULL;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "promocion" WHERE "fecha_inicio" IS NULL) THEN RAISE EXCEPTION 'Null data in promocion.fecha_inicio'; END IF; END $$;
ALTER TABLE "promocion" ALTER COLUMN "fecha_inicio" TYPE timestamp with time zone USING ("fecha_inicio"::timestamp AT TIME ZONE 'UTC');
ALTER TABLE "promocion" ALTER COLUMN "fecha_inicio" SET NOT NULL;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "promocion" WHERE "fecha_fin" IS NULL) THEN RAISE EXCEPTION 'Null data in promocion.fecha_fin'; END IF; END $$;
ALTER TABLE "promocion" ALTER COLUMN "fecha_fin" TYPE timestamp with time zone USING ("fecha_fin"::timestamp AT TIME ZONE 'UTC');
ALTER TABLE "promocion" ALTER COLUMN "fecha_fin" SET NOT NULL;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "promocion" WHERE "activo" IS NULL) THEN RAISE EXCEPTION 'Null data in promocion.activo'; END IF; END $$;
ALTER TABLE "promocion" ALTER COLUMN "activo" SET NOT NULL;
ALTER TABLE "promocion" RENAME CONSTRAINT "promocion_pkey" TO "pk_promocion";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "rol" WHERE "rol_id" IS NULL) THEN RAISE EXCEPTION 'Null data in rol.rol_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "rol" WHERE "nombre" IS NULL) THEN RAISE EXCEPTION 'Null data in rol.nombre'; END IF; END $$;
ALTER TABLE "rol" ALTER COLUMN "nombre" TYPE text;
ALTER TABLE "rol" RENAME CONSTRAINT "rol_pkey" TO "pk_rol";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "sucursal" WHERE "sucursal_id" IS NULL) THEN RAISE EXCEPTION 'Null data in sucursal.sucursal_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "sucursal" WHERE "nombre" IS NULL) THEN RAISE EXCEPTION 'Null data in sucursal.nombre'; END IF; END $$;
ALTER TABLE "sucursal" ALTER COLUMN "nombre" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "sucursal" WHERE "direccion" IS NULL) THEN RAISE EXCEPTION 'Null data in sucursal.direccion'; END IF; END $$;
ALTER TABLE "sucursal" ALTER COLUMN "direccion" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "sucursal" WHERE "telefono" IS NULL) THEN RAISE EXCEPTION 'Null data in sucursal.telefono'; END IF; END $$;
ALTER TABLE "sucursal" ALTER COLUMN "telefono" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "sucursal" WHERE "email" IS NULL) THEN RAISE EXCEPTION 'Null data in sucursal.email'; END IF; END $$;
ALTER TABLE "sucursal" ALTER COLUMN "email" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "sucursal" WHERE "imagen_url" IS NULL) THEN RAISE EXCEPTION 'Null data in sucursal.imagen_url'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "sucursal" WHERE "activo" IS NULL) THEN RAISE EXCEPTION 'Null data in sucursal.activo'; END IF; END $$;
ALTER TABLE "sucursal" RENAME CONSTRAINT "sucursal_pkey" TO "pk_sucursal";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "carrito" WHERE "carrito_id" IS NULL) THEN RAISE EXCEPTION 'Null data in carrito.carrito_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "carrito" WHERE "fecha_creacion" IS NULL) THEN RAISE EXCEPTION 'Null data in carrito.fecha_creacion'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "carrito" WHERE "total" IS NULL) THEN RAISE EXCEPTION 'Null data in carrito.total'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "carrito" WHERE "cliente_id" IS NULL) THEN RAISE EXCEPTION 'Null data in carrito.cliente_id'; END IF; END $$;
ALTER TABLE "carrito" RENAME CONSTRAINT "carrito_pkey" TO "pk_carrito";
ALTER TABLE "carrito" RENAME CONSTRAINT "fk_carrito_cliente" TO "fk_carrito_cliente_cliente_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "producto" WHERE "producto_id" IS NULL) THEN RAISE EXCEPTION 'Null data in producto.producto_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "producto" WHERE "nombre" IS NULL) THEN RAISE EXCEPTION 'Null data in producto.nombre'; END IF; END $$;
ALTER TABLE "producto" ALTER COLUMN "nombre" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "producto" WHERE "descripcion" IS NULL) THEN RAISE EXCEPTION 'Null data in producto.descripcion'; END IF; END $$;
ALTER TABLE "producto" ALTER COLUMN "descripcion" TYPE text;
ALTER TABLE "producto" ALTER COLUMN "descripcion" SET NOT NULL;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "producto" WHERE "sku" IS NULL) THEN RAISE EXCEPTION 'Null data in producto.sku'; END IF; END $$;
ALTER TABLE "producto" ALTER COLUMN "sku" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "producto" WHERE "precio_unitario" IS NULL) THEN RAISE EXCEPTION 'Null data in producto.precio_unitario'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "producto" WHERE "imagen_url" IS NULL) THEN RAISE EXCEPTION 'Null data in producto.imagen_url'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "producto" WHERE "activo" IS NULL) THEN RAISE EXCEPTION 'Null data in producto.activo'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "producto" WHERE "creado_el" IS NULL) THEN RAISE EXCEPTION 'Null data in producto.creado_el'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "producto" WHERE "marca_id" IS NULL) THEN RAISE EXCEPTION 'Null data in producto.marca_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "producto" WHERE "categoria_producto_id" IS NULL) THEN RAISE EXCEPTION 'Null data in producto.categoria_producto_id'; END IF; END $$;
ALTER TABLE "producto" RENAME CONSTRAINT "producto_pkey" TO "pk_producto";
ALTER TABLE "producto" RENAME CONSTRAINT "fk_producto_categoria" TO "fk_producto_categorias_categoria_producto_id";
ALTER TABLE "producto" RENAME CONSTRAINT "fk_producto_marca" TO "fk_producto_marcas_marca_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cotizacion" WHERE "cotizacion_id" IS NULL) THEN RAISE EXCEPTION 'Null data in cotizacion.cotizacion_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cotizacion" WHERE "fecha" IS NULL) THEN RAISE EXCEPTION 'Null data in cotizacion.fecha'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cotizacion" WHERE "total_estimado" IS NULL) THEN RAISE EXCEPTION 'Null data in cotizacion.total_estimado'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cotizacion" WHERE "estado" IS NULL) THEN RAISE EXCEPTION 'Null data in cotizacion.estado'; END IF; END $$;
ALTER TABLE "cotizacion" ALTER COLUMN "estado" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cotizacion" WHERE "cliente_id" IS NULL) THEN RAISE EXCEPTION 'Null data in cotizacion.cliente_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "cotizacion" WHERE "sucursal_id" IS NULL) THEN RAISE EXCEPTION 'Null data in cotizacion.sucursal_id'; END IF; END $$;
ALTER TABLE "cotizacion" RENAME CONSTRAINT "cotizacion_pkey" TO "pk_cotizacion";
ALTER TABLE "cotizacion" RENAME CONSTRAINT "fk_cotizacion_cliente" TO "fk_cotizacion_cliente_cliente_id";
ALTER TABLE "cotizacion" RENAME CONSTRAINT "fk_cotizacion_sucursal" TO "fk_cotizacion_sucursal_sucursal_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "traslado" WHERE "traslado_id" IS NULL) THEN RAISE EXCEPTION 'Null data in traslado.traslado_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "traslado" WHERE "serie" IS NULL) THEN RAISE EXCEPTION 'Null data in traslado.serie'; END IF; END $$;
ALTER TABLE "traslado" ALTER COLUMN "serie" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "traslado" WHERE "fecha_solicitud" IS NULL) THEN RAISE EXCEPTION 'Null data in traslado.fecha_solicitud'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "traslado" WHERE "estado" IS NULL) THEN RAISE EXCEPTION 'Null data in traslado.estado'; END IF; END $$;
ALTER TABLE "traslado" ALTER COLUMN "estado" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "traslado" WHERE "sucursal_origen_id" IS NULL) THEN RAISE EXCEPTION 'Null data in traslado.sucursal_origen_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "traslado" WHERE "sucursal_destino_id" IS NULL) THEN RAISE EXCEPTION 'Null data in traslado.sucursal_destino_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "traslado" WHERE "usuario_id" IS NULL) THEN RAISE EXCEPTION 'Null data in traslado.usuario_id'; END IF; END $$;
ALTER TABLE "traslado" RENAME CONSTRAINT "traslado_pkey" TO "pk_traslado";
ALTER TABLE "traslado" RENAME CONSTRAINT "fk_traslado_destino" TO "fk_traslado_sucursal_sucursal_destino_id";
ALTER TABLE "traslado" RENAME CONSTRAINT "fk_traslado_origen" TO "fk_traslado_sucursal_sucursal_origen_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "usuario" WHERE "usuario_id" IS NULL) THEN RAISE EXCEPTION 'Null data in usuario.usuario_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "usuario" WHERE "nombre" IS NULL) THEN RAISE EXCEPTION 'Null data in usuario.nombre'; END IF; END $$;
ALTER TABLE "usuario" ALTER COLUMN "nombre" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "usuario" WHERE "nombre_usuario" IS NULL) THEN RAISE EXCEPTION 'Null data in usuario.nombre_usuario'; END IF; END $$;
ALTER TABLE "usuario" ALTER COLUMN "nombre_usuario" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "usuario" WHERE "contrasena" IS NULL) THEN RAISE EXCEPTION 'Null data in usuario.contrasena'; END IF; END $$;
ALTER TABLE "usuario" ALTER COLUMN "contrasena" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "usuario" WHERE "email" IS NULL) THEN RAISE EXCEPTION 'Null data in usuario.email'; END IF; END $$;
ALTER TABLE "usuario" ALTER COLUMN "email" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "usuario" WHERE "imagen_url" IS NULL) THEN RAISE EXCEPTION 'Null data in usuario.imagen_url'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "usuario" WHERE "creado_el" IS NULL) THEN RAISE EXCEPTION 'Null data in usuario.creado_el'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "usuario" WHERE "activo" IS NULL) THEN RAISE EXCEPTION 'Null data in usuario.activo'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "usuario" WHERE "rol_id" IS NULL) THEN RAISE EXCEPTION 'Null data in usuario.rol_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "usuario" WHERE "sucursal_id" IS NULL) THEN RAISE EXCEPTION 'Null data in usuario.sucursal_id'; END IF; END $$;
ALTER TABLE "usuario" ALTER COLUMN "sucursal_id" SET NOT NULL;
ALTER TABLE "usuario" RENAME CONSTRAINT "usuario_pkey" TO "pk_usuario";
ALTER TABLE "usuario" RENAME CONSTRAINT "fk_usuario_rol" TO "fk_usuario_roles_rol_id";
ALTER TABLE "usuario" RENAME CONSTRAINT "fk_usuario_sucursal" TO "fk_usuario_sucursal_sucursal_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_carrito" WHERE "detalle_carrito_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_carrito.detalle_carrito_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_carrito" WHERE "cantidad" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_carrito.cantidad'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_carrito" WHERE "precio_unitario" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_carrito.precio_unitario'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_carrito" WHERE "subtotal" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_carrito.subtotal'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_carrito" WHERE "carrito_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_carrito.carrito_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_carrito" WHERE "producto_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_carrito.producto_id'; END IF; END $$;
ALTER TABLE "detalle_carrito" RENAME CONSTRAINT "detalle_carrito_pkey" TO "pk_detalle_carrito";
ALTER TABLE "detalle_carrito" RENAME CONSTRAINT "fk_detalle_carrito" TO "fk_detalle_carrito_carritos_carrito_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "inventario" WHERE "inventario_id" IS NULL) THEN RAISE EXCEPTION 'Null data in inventario.inventario_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "inventario" WHERE "producto_id" IS NULL) THEN RAISE EXCEPTION 'Null data in inventario.producto_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "inventario" WHERE "sucursal_id" IS NULL) THEN RAISE EXCEPTION 'Null data in inventario.sucursal_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "inventario" WHERE "stock" IS NULL) THEN RAISE EXCEPTION 'Null data in inventario.stock'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "inventario" WHERE "activo" IS NULL) THEN RAISE EXCEPTION 'Null data in inventario.activo'; END IF; END $$;
ALTER TABLE "inventario" RENAME CONSTRAINT "inventario_pkey" TO "pk_inventario";
ALTER TABLE "inventario" RENAME CONSTRAINT "fk_inventario_producto" TO "fk_inventario_producto_producto_id";
ALTER TABLE "inventario" RENAME CONSTRAINT "fk_inventario_sucursal" TO "fk_inventario_sucursales_sucursal_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "promocion_producto" WHERE "promocion_producto_id" IS NULL) THEN RAISE EXCEPTION 'Null data in promocion_producto.promocion_producto_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "promocion_producto" WHERE "producto_id" IS NULL) THEN RAISE EXCEPTION 'Null data in promocion_producto.producto_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "promocion_producto" WHERE "promocion_id" IS NULL) THEN RAISE EXCEPTION 'Null data in promocion_producto.promocion_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "promocion_producto" WHERE "activo" IS NULL) THEN RAISE EXCEPTION 'Null data in promocion_producto.activo'; END IF; END $$;
ALTER TABLE "promocion_producto" RENAME CONSTRAINT "promocion_producto_pkey" TO "pk_promocion_producto";
ALTER TABLE "promocion_producto" RENAME CONSTRAINT "fk_producto" TO "fk_promocion_producto_producto_producto_id";
ALTER TABLE "promocion_producto" RENAME CONSTRAINT "fk_promocion" TO "fk_promocion_producto_promocion_promocion_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_cotizacion" WHERE "detalle_cotizacion_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_cotizacion.detalle_cotizacion_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_cotizacion" WHERE "cantidad" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_cotizacion.cantidad'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_cotizacion" WHERE "precio_unitario" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_cotizacion.precio_unitario'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_cotizacion" WHERE "subtotal" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_cotizacion.subtotal'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_cotizacion" WHERE "existencia_disponible" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_cotizacion.existencia_disponible'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_cotizacion" WHERE "cotizacion_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_cotizacion.cotizacion_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_cotizacion" WHERE "producto_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_cotizacion.producto_id'; END IF; END $$;
ALTER TABLE "detalle_cotizacion" RENAME CONSTRAINT "detalle_cotizacion_pkey" TO "pk_detalle_cotizacion";
ALTER TABLE "detalle_cotizacion" RENAME CONSTRAINT "fk_detalle_cotizacion" TO "fk_detalle_cotizacion_cotizaciones_cotizacion_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_traslado" WHERE "detalle_traslado_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_traslado.detalle_traslado_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_traslado" WHERE "cantidad" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_traslado.cantidad'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_traslado" WHERE "activo" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_traslado.activo'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_traslado" WHERE "traslado_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_traslado.traslado_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_traslado" WHERE "producto_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_traslado.producto_id'; END IF; END $$;
ALTER TABLE "detalle_traslado" RENAME CONSTRAINT "detalle_traslado_pkey" TO "pk_detalle_traslado";
ALTER TABLE "detalle_traslado" RENAME CONSTRAINT "fk_detalle_producto" TO "fk_detalle_traslado_producto_producto_id";
ALTER TABLE "detalle_traslado" RENAME CONSTRAINT "fk_detalle_traslado" TO "fk_detalle_traslado_traslado_traslado_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "venta" WHERE "venta_id" IS NULL) THEN RAISE EXCEPTION 'Null data in venta.venta_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "venta" WHERE "serie" IS NULL) THEN RAISE EXCEPTION 'Null data in venta.serie'; END IF; END $$;
ALTER TABLE "venta" ALTER COLUMN "serie" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "venta" WHERE "fecha" IS NULL) THEN RAISE EXCEPTION 'Null data in venta.fecha'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "venta" WHERE "total" IS NULL) THEN RAISE EXCEPTION 'Null data in venta.total'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "venta" WHERE "estado" IS NULL) THEN RAISE EXCEPTION 'Null data in venta.estado'; END IF; END $$;
ALTER TABLE "venta" ALTER COLUMN "estado" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "venta" WHERE "cliente_id" IS NULL) THEN RAISE EXCEPTION 'Null data in venta.cliente_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "venta" WHERE "sucursal_id" IS NULL) THEN RAISE EXCEPTION 'Null data in venta.sucursal_id'; END IF; END $$;
ALTER TABLE "venta" RENAME CONSTRAINT "venta_pkey" TO "pk_venta";
ALTER TABLE "venta" RENAME CONSTRAINT "fk_venta_cliente" TO "fk_venta_cliente_cliente_id";
ALTER TABLE "venta" RENAME CONSTRAINT "fk_venta_usuario" TO "fk_venta_usuario_usuario_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_venta" WHERE "detalle_venta_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_venta.detalle_venta_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_venta" WHERE "cantidad" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_venta.cantidad'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_venta" WHERE "precio_unitario" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_venta.precio_unitario'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_venta" WHERE "precio_original" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_venta.precio_original'; END IF; END $$;
ALTER TABLE "detalle_venta" ALTER COLUMN "precio_original" SET NOT NULL;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_venta" WHERE "subtotal" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_venta.subtotal'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_venta" WHERE "activo" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_venta.activo'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_venta" WHERE "venta_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_venta.venta_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "detalle_venta" WHERE "producto_id" IS NULL) THEN RAISE EXCEPTION 'Null data in detalle_venta.producto_id'; END IF; END $$;
ALTER TABLE "detalle_venta" RENAME CONSTRAINT "detalle_venta_pkey" TO "pk_detalle_venta";
ALTER TABLE "detalle_venta" RENAME CONSTRAINT "fk_detalle_producto_venta" TO "fk_detalle_venta_producto_producto_id";
ALTER TABLE "detalle_venta" RENAME CONSTRAINT "fk_detalle_venta_promocion" TO "fk_detalle_venta_promocion_promocion_id";
ALTER TABLE "detalle_venta" RENAME CONSTRAINT "fk_detalle_venta" TO "fk_detalle_venta_venta_venta_id";
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "log" WHERE "log_id" IS NULL) THEN RAISE EXCEPTION 'Null data in log.log_id'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "log" WHERE "fecha" IS NULL) THEN RAISE EXCEPTION 'Null data in log.fecha'; END IF; END $$;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "log" WHERE "accion" IS NULL) THEN RAISE EXCEPTION 'Null data in log.accion'; END IF; END $$;
ALTER TABLE "log" ALTER COLUMN "accion" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "log" WHERE "observacion" IS NULL) THEN RAISE EXCEPTION 'Null data in log.observacion'; END IF; END $$;
ALTER TABLE "log" ALTER COLUMN "observacion" TYPE text;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "log" WHERE "sucursal_id" IS NULL) THEN RAISE EXCEPTION 'Null data in log.sucursal_id'; END IF; END $$;
ALTER TABLE "log" ALTER COLUMN "sucursal_id" SET NOT NULL;
DO $$ BEGIN IF EXISTS (SELECT 1 FROM "log" WHERE "usuario_id" IS NULL) THEN RAISE EXCEPTION 'Null data in log.usuario_id'; END IF; END $$;
ALTER TABLE "log" RENAME CONSTRAINT "log_pkey" TO "pk_log";
ALTER TABLE "log" RENAME CONSTRAINT "fk_log_usuario" TO "fk_log_usuario_usuario_id";
ALTER TABLE "log" RENAME CONSTRAINT "fk_log_venta" TO "fk_log_ventas_venta_id";
CREATE INDEX ix_carrito_cliente_id ON carrito (cliente_id);

CREATE INDEX ix_cotizacion_cliente_id ON cotizacion (cliente_id);

CREATE INDEX ix_cotizacion_sucursal_id ON cotizacion (sucursal_id);

CREATE INDEX ix_detalle_carrito_carrito_id ON detalle_carrito (carrito_id);

CREATE INDEX ix_detalle_cotizacion_cotizacion_id ON detalle_cotizacion (cotizacion_id);

CREATE INDEX ix_detalle_traslado_producto_id ON detalle_traslado (producto_id);

CREATE INDEX ix_detalle_traslado_traslado_id ON detalle_traslado (traslado_id);

CREATE INDEX ix_detalle_venta_producto_id ON detalle_venta (producto_id);

CREATE INDEX ix_detalle_venta_promocion_id ON detalle_venta (promocion_id);

CREATE INDEX ix_detalle_venta_venta_id ON detalle_venta (venta_id);

CREATE UNIQUE INDEX ix_inventario_producto_id_sucursal_id ON inventario (producto_id, sucursal_id);

CREATE INDEX ix_inventario_sucursal_id ON inventario (sucursal_id);

CREATE INDEX ix_log_usuario_id ON log (usuario_id);

CREATE INDEX ix_log_venta_id ON log (venta_id);

CREATE INDEX ix_producto_categoria_producto_id ON producto (categoria_producto_id);

CREATE INDEX ix_producto_marca_id ON producto (marca_id);

CREATE UNIQUE INDEX ix_promocion_producto_producto_id_promocion_id ON promocion_producto (producto_id, promocion_id);

CREATE INDEX ix_promocion_producto_promocion_id ON promocion_producto (promocion_id);

CREATE UNIQUE INDEX ix_traslado_serie ON traslado (serie);

CREATE INDEX ix_traslado_sucursal_destino_id ON traslado (sucursal_destino_id);

CREATE INDEX ix_traslado_sucursal_origen_id ON traslado (sucursal_origen_id);

CREATE INDEX ix_usuario_rol_id ON usuario (rol_id);

CREATE INDEX ix_usuario_sucursal_id ON usuario (sucursal_id);

CREATE INDEX ix_venta_cliente_id ON venta (cliente_id);

CREATE UNIQUE INDEX ix_venta_serie ON venta (serie);

CREATE INDEX ix_venta_usuario_id ON venta (usuario_id);

INSERT INTO "__EFMigrationsHistory" (migration_id,product_version) VALUES ('20261203065520_InitialCreate','10.0.15');
COMMIT;
