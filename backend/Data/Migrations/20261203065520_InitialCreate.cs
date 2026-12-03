using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categoria_producto",
                columns: table => new
                {
                    categoria_producto_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_categoria_producto", x => x.categoria_producto_id);
                });

            migrationBuilder.CreateTable(
                name: "cliente",
                columns: table => new
                {
                    cliente_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    telefono = table.Column<string>(type: "text", nullable: false),
                    direccion = table.Column<string>(type: "text", nullable: false),
                    imagen_url = table.Column<string>(type: "text", nullable: false),
                    nombre_usuario = table.Column<string>(type: "text", nullable: false),
                    contrasena = table.Column<string>(type: "text", nullable: false),
                    fecha_registro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cliente", x => x.cliente_id);
                });

            migrationBuilder.CreateTable(
                name: "marca",
                columns: table => new
                {
                    marca_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    imagen_url = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_marca", x => x.marca_id);
                });

            migrationBuilder.CreateTable(
                name: "promocion",
                columns: table => new
                {
                    promocion_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    tipo_descuento = table.Column<string>(type: "text", nullable: false),
                    valor_descuento = table.Column<decimal>(type: "numeric", nullable: false),
                    fecha_inicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_fin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_promocion", x => x.promocion_id);
                });

            migrationBuilder.CreateTable(
                name: "rol",
                columns: table => new
                {
                    rol_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_rol", x => x.rol_id);
                });

            migrationBuilder.CreateTable(
                name: "sucursal",
                columns: table => new
                {
                    sucursal_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    direccion = table.Column<string>(type: "text", nullable: false),
                    telefono = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    imagen_url = table.Column<string>(type: "text", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sucursal", x => x.sucursal_id);
                });

            migrationBuilder.CreateTable(
                name: "carrito",
                columns: table => new
                {
                    carrito_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    total = table.Column<decimal>(type: "numeric", nullable: false),
                    cliente_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_carrito", x => x.carrito_id);
                    table.ForeignKey(
                        name: "fk_carrito_cliente_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "cliente",
                        principalColumn: "cliente_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "producto",
                columns: table => new
                {
                    producto_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: false),
                    sku = table.Column<string>(type: "text", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric", nullable: false),
                    imagen_url = table.Column<string>(type: "text", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    creado_el = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    marca_id = table.Column<int>(type: "integer", nullable: false),
                    categoria_producto_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_producto", x => x.producto_id);
                    table.ForeignKey(
                        name: "fk_producto_categorias_categoria_producto_id",
                        column: x => x.categoria_producto_id,
                        principalTable: "categoria_producto",
                        principalColumn: "categoria_producto_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_producto_marcas_marca_id",
                        column: x => x.marca_id,
                        principalTable: "marca",
                        principalColumn: "marca_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cotizacion",
                columns: table => new
                {
                    cotizacion_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    total_estimado = table.Column<decimal>(type: "numeric", nullable: false),
                    estado = table.Column<string>(type: "text", nullable: false),
                    cliente_id = table.Column<int>(type: "integer", nullable: false),
                    sucursal_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cotizacion", x => x.cotizacion_id);
                    table.ForeignKey(
                        name: "fk_cotizacion_cliente_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "cliente",
                        principalColumn: "cliente_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cotizacion_sucursal_sucursal_id",
                        column: x => x.sucursal_id,
                        principalTable: "sucursal",
                        principalColumn: "sucursal_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "traslado",
                columns: table => new
                {
                    traslado_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    serie = table.Column<string>(type: "text", nullable: false),
                    fecha_solicitud = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_envio = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_recepcion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    estado = table.Column<string>(type: "text", nullable: false),
                    sucursal_origen_id = table.Column<int>(type: "integer", nullable: false),
                    sucursal_destino_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_traslado", x => x.traslado_id);
                    table.ForeignKey(
                        name: "fk_traslado_sucursal_sucursal_destino_id",
                        column: x => x.sucursal_destino_id,
                        principalTable: "sucursal",
                        principalColumn: "sucursal_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_traslado_sucursal_sucursal_origen_id",
                        column: x => x.sucursal_origen_id,
                        principalTable: "sucursal",
                        principalColumn: "sucursal_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "usuario",
                columns: table => new
                {
                    usuario_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    nombre_usuario = table.Column<string>(type: "text", nullable: false),
                    contrasena = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    imagen_url = table.Column<string>(type: "text", nullable: false),
                    creado_el = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    rol_id = table.Column<int>(type: "integer", nullable: false),
                    sucursal_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usuario", x => x.usuario_id);
                    table.ForeignKey(
                        name: "fk_usuario_roles_rol_id",
                        column: x => x.rol_id,
                        principalTable: "rol",
                        principalColumn: "rol_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_usuario_sucursal_sucursal_id",
                        column: x => x.sucursal_id,
                        principalTable: "sucursal",
                        principalColumn: "sucursal_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "detalle_carrito",
                columns: table => new
                {
                    detalle_carrito_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric", nullable: false),
                    carrito_id = table.Column<int>(type: "integer", nullable: false),
                    producto_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_detalle_carrito", x => x.detalle_carrito_id);
                    table.ForeignKey(
                        name: "fk_detalle_carrito_carritos_carrito_id",
                        column: x => x.carrito_id,
                        principalTable: "carrito",
                        principalColumn: "carrito_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "inventario",
                columns: table => new
                {
                    inventario_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    producto_id = table.Column<int>(type: "integer", nullable: false),
                    sucursal_id = table.Column<int>(type: "integer", nullable: false),
                    stock = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_inventario", x => x.inventario_id);
                    table.ForeignKey(
                        name: "fk_inventario_producto_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "producto_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_inventario_sucursales_sucursal_id",
                        column: x => x.sucursal_id,
                        principalTable: "sucursal",
                        principalColumn: "sucursal_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "promocion_producto",
                columns: table => new
                {
                    promocion_producto_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    producto_id = table.Column<int>(type: "integer", nullable: false),
                    promocion_id = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_promocion_producto", x => x.promocion_producto_id);
                    table.ForeignKey(
                        name: "fk_promocion_producto_producto_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "producto_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_promocion_producto_promocion_promocion_id",
                        column: x => x.promocion_id,
                        principalTable: "promocion",
                        principalColumn: "promocion_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "detalle_cotizacion",
                columns: table => new
                {
                    detalle_cotizacion_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric", nullable: false),
                    existencia_disponible = table.Column<bool>(type: "boolean", nullable: false),
                    cotizacion_id = table.Column<int>(type: "integer", nullable: false),
                    producto_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_detalle_cotizacion", x => x.detalle_cotizacion_id);
                    table.ForeignKey(
                        name: "fk_detalle_cotizacion_cotizaciones_cotizacion_id",
                        column: x => x.cotizacion_id,
                        principalTable: "cotizacion",
                        principalColumn: "cotizacion_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "detalle_traslado",
                columns: table => new
                {
                    detalle_traslado_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    traslado_id = table.Column<int>(type: "integer", nullable: false),
                    producto_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_detalle_traslado", x => x.detalle_traslado_id);
                    table.ForeignKey(
                        name: "fk_detalle_traslado_producto_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "producto_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_detalle_traslado_traslado_traslado_id",
                        column: x => x.traslado_id,
                        principalTable: "traslado",
                        principalColumn: "traslado_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "venta",
                columns: table => new
                {
                    venta_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    serie = table.Column<string>(type: "text", nullable: false),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    total = table.Column<decimal>(type: "numeric", nullable: false),
                    estado = table.Column<string>(type: "text", nullable: false),
                    cliente_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: true),
                    sucursal_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_venta", x => x.venta_id);
                    table.ForeignKey(
                        name: "fk_venta_cliente_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "cliente",
                        principalColumn: "cliente_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_venta_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuario",
                        principalColumn: "usuario_id");
                });

            migrationBuilder.CreateTable(
                name: "detalle_venta",
                columns: table => new
                {
                    detalle_venta_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric", nullable: false),
                    precio_original = table.Column<decimal>(type: "numeric", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    venta_id = table.Column<int>(type: "integer", nullable: false),
                    producto_id = table.Column<int>(type: "integer", nullable: false),
                    promocion_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_detalle_venta", x => x.detalle_venta_id);
                    table.ForeignKey(
                        name: "fk_detalle_venta_producto_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "producto_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_detalle_venta_promocion_promocion_id",
                        column: x => x.promocion_id,
                        principalTable: "promocion",
                        principalColumn: "promocion_id");
                    table.ForeignKey(
                        name: "fk_detalle_venta_venta_venta_id",
                        column: x => x.venta_id,
                        principalTable: "venta",
                        principalColumn: "venta_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "log",
                columns: table => new
                {
                    log_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    accion = table.Column<string>(type: "text", nullable: false),
                    observacion = table.Column<string>(type: "text", nullable: false),
                    sucursal_id = table.Column<int>(type: "integer", nullable: false),
                    venta_id = table.Column<int>(type: "integer", nullable: true),
                    usuario_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_log", x => x.log_id);
                    table.ForeignKey(
                        name: "fk_log_usuario_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuario",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_log_ventas_venta_id",
                        column: x => x.venta_id,
                        principalTable: "venta",
                        principalColumn: "venta_id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_carrito_cliente_id",
                table: "carrito",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ix_cotizacion_cliente_id",
                table: "cotizacion",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ix_cotizacion_sucursal_id",
                table: "cotizacion",
                column: "sucursal_id");

            migrationBuilder.CreateIndex(
                name: "ix_detalle_carrito_carrito_id",
                table: "detalle_carrito",
                column: "carrito_id");

            migrationBuilder.CreateIndex(
                name: "ix_detalle_cotizacion_cotizacion_id",
                table: "detalle_cotizacion",
                column: "cotizacion_id");

            migrationBuilder.CreateIndex(
                name: "ix_detalle_traslado_producto_id",
                table: "detalle_traslado",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "ix_detalle_traslado_traslado_id",
                table: "detalle_traslado",
                column: "traslado_id");

            migrationBuilder.CreateIndex(
                name: "ix_detalle_venta_producto_id",
                table: "detalle_venta",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "ix_detalle_venta_promocion_id",
                table: "detalle_venta",
                column: "promocion_id");

            migrationBuilder.CreateIndex(
                name: "ix_detalle_venta_venta_id",
                table: "detalle_venta",
                column: "venta_id");

            migrationBuilder.CreateIndex(
                name: "ix_inventario_producto_id_sucursal_id",
                table: "inventario",
                columns: new[] { "producto_id", "sucursal_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_inventario_sucursal_id",
                table: "inventario",
                column: "sucursal_id");

            migrationBuilder.CreateIndex(
                name: "ix_log_usuario_id",
                table: "log",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "ix_log_venta_id",
                table: "log",
                column: "venta_id");

            migrationBuilder.CreateIndex(
                name: "ix_producto_categoria_producto_id",
                table: "producto",
                column: "categoria_producto_id");

            migrationBuilder.CreateIndex(
                name: "ix_producto_marca_id",
                table: "producto",
                column: "marca_id");

            migrationBuilder.CreateIndex(
                name: "ix_promocion_producto_producto_id_promocion_id",
                table: "promocion_producto",
                columns: new[] { "producto_id", "promocion_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_promocion_producto_promocion_id",
                table: "promocion_producto",
                column: "promocion_id");

            migrationBuilder.CreateIndex(
                name: "ix_traslado_serie",
                table: "traslado",
                column: "serie",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_traslado_sucursal_destino_id",
                table: "traslado",
                column: "sucursal_destino_id");

            migrationBuilder.CreateIndex(
                name: "ix_traslado_sucursal_origen_id",
                table: "traslado",
                column: "sucursal_origen_id");

            migrationBuilder.CreateIndex(
                name: "ix_usuario_rol_id",
                table: "usuario",
                column: "rol_id");

            migrationBuilder.CreateIndex(
                name: "ix_usuario_sucursal_id",
                table: "usuario",
                column: "sucursal_id");

            migrationBuilder.CreateIndex(
                name: "ix_venta_cliente_id",
                table: "venta",
                column: "cliente_id");

            migrationBuilder.CreateIndex(
                name: "ix_venta_serie",
                table: "venta",
                column: "serie",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_venta_usuario_id",
                table: "venta",
                column: "usuario_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "detalle_carrito");

            migrationBuilder.DropTable(
                name: "detalle_cotizacion");

            migrationBuilder.DropTable(
                name: "detalle_traslado");

            migrationBuilder.DropTable(
                name: "detalle_venta");

            migrationBuilder.DropTable(
                name: "inventario");

            migrationBuilder.DropTable(
                name: "log");

            migrationBuilder.DropTable(
                name: "promocion_producto");

            migrationBuilder.DropTable(
                name: "carrito");

            migrationBuilder.DropTable(
                name: "cotizacion");

            migrationBuilder.DropTable(
                name: "traslado");

            migrationBuilder.DropTable(
                name: "venta");

            migrationBuilder.DropTable(
                name: "producto");

            migrationBuilder.DropTable(
                name: "promocion");

            migrationBuilder.DropTable(
                name: "cliente");

            migrationBuilder.DropTable(
                name: "usuario");

            migrationBuilder.DropTable(
                name: "categoria_producto");

            migrationBuilder.DropTable(
                name: "marca");

            migrationBuilder.DropTable(
                name: "rol");

            migrationBuilder.DropTable(
                name: "sucursal");
        }
    }
}
