-- For an EXISTING database only. Review its schema and take a backup first.
-- Do not run InitialCreate against an existing database without a baseline plan.
-- The whole script rolls back if duplicates exist; it does not delete any rows.
BEGIN;
DO $$
BEGIN
    IF EXISTS (SELECT 1 FROM inventario GROUP BY producto_id, sucursal_id HAVING count(*) > 1)
       OR EXISTS (SELECT 1 FROM venta GROUP BY serie HAVING count(*) > 1)
       OR EXISTS (SELECT 1 FROM traslado GROUP BY serie HAVING count(*) > 1)
       OR EXISTS (SELECT 1 FROM promocion_producto GROUP BY producto_id, promocion_id HAVING count(*) > 1)
       OR EXISTS (SELECT 1 FROM usuario GROUP BY nombre_usuario HAVING count(*) > 1)
       OR EXISTS (SELECT 1 FROM cliente GROUP BY nombre_usuario HAVING count(*) > 1)
       OR EXISTS (SELECT 1 FROM producto GROUP BY sku HAVING count(*) > 1)
       OR EXISTS (SELECT 1 FROM marca GROUP BY nombre HAVING count(*) > 1)
       OR EXISTS (SELECT 1 FROM categoria_producto GROUP BY nombre HAVING count(*) > 1)
       OR EXISTS (SELECT 1 FROM promocion GROUP BY nombre HAVING count(*) > 1)
       OR EXISTS (SELECT 1 FROM inventario WHERE stock < 0)
    THEN
        RAISE EXCEPTION 'Resolve duplicate identifiers/names or negative stock before applying integrity constraints.';
    END IF;
END $$;
CREATE UNIQUE INDEX IF NOT EXISTS ix_inventario_producto_id_sucursal_id ON inventario (producto_id, sucursal_id);
CREATE UNIQUE INDEX IF NOT EXISTS ix_venta_serie ON venta (serie);
CREATE UNIQUE INDEX IF NOT EXISTS ix_traslado_serie ON traslado (serie);
CREATE UNIQUE INDEX IF NOT EXISTS ix_promocion_producto_producto_id_promocion_id ON promocion_producto (producto_id, promocion_id);
CREATE UNIQUE INDEX IF NOT EXISTS ix_usuario_nombre_usuario ON usuario (nombre_usuario);
CREATE UNIQUE INDEX IF NOT EXISTS ix_cliente_nombre_usuario ON cliente (nombre_usuario);
CREATE UNIQUE INDEX IF NOT EXISTS ix_producto_sku ON producto (sku);
CREATE UNIQUE INDEX IF NOT EXISTS ix_marca_nombre ON marca (nombre);
CREATE UNIQUE INDEX IF NOT EXISTS ix_categoria_producto_nombre ON categoria_producto (nombre);
CREATE UNIQUE INDEX IF NOT EXISTS ix_promocion_nombre ON promocion (nombre);
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid = 'inventario'::regclass AND conname = 'ck_inventario_stock_nonnegative') THEN
        ALTER TABLE inventario ADD CONSTRAINT ck_inventario_stock_nonnegative CHECK (stock >= 0);
    END IF;
END $$;
COMMIT;
