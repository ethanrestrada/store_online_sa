using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class CustomerOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "pedido",
                columns: table => new
                {
                    pedido_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    solicitud_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cliente_id = table.Column<int>(type: "integer", nullable: false),
                    sucursal_id = table.Column<int>(type: "integer", nullable: false),
                    fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    estado = table.Column<string>(type: "text", nullable: false),
                    total_estimado = table.Column<decimal>(type: "numeric", nullable: false),
                    venta_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pedido", x => x.pedido_id);
                    table.CheckConstraint("ck_pedido_estado", "estado IN ('PENDIENTE', 'CONVERTIDO', 'ANULADO')");
                    table.CheckConstraint("ck_pedido_total", "total_estimado >= 0");
                    table.ForeignKey(
                        name: "fk_pedido_clientes_cliente_id",
                        column: x => x.cliente_id,
                        principalTable: "cliente",
                        principalColumn: "cliente_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pedido_sucursales_sucursal_id",
                        column: x => x.sucursal_id,
                        principalTable: "sucursal",
                        principalColumn: "sucursal_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pedido_ventas_venta_id",
                        column: x => x.venta_id,
                        principalTable: "venta",
                        principalColumn: "venta_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "detalle_pedido",
                columns: table => new
                {
                    detalle_pedido_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pedido_id = table.Column<int>(type: "integer", nullable: false),
                    producto_id = table.Column<int>(type: "integer", nullable: false),
                    nombre_producto = table.Column<string>(type: "text", nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric", nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_detalle_pedido", x => x.detalle_pedido_id);
                    table.CheckConstraint("ck_detalle_pedido_cantidad", "cantidad > 0");
                    table.ForeignKey(
                        name: "fk_detalle_pedido_pedidos_pedido_id",
                        column: x => x.pedido_id,
                        principalTable: "pedido",
                        principalColumn: "pedido_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_detalle_pedido_productos_producto_id",
                        column: x => x.producto_id,
                        principalTable: "producto",
                        principalColumn: "producto_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_detalle_pedido_pedido_id_producto_id",
                table: "detalle_pedido",
                columns: new[] { "pedido_id", "producto_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_detalle_pedido_producto_id",
                table: "detalle_pedido",
                column: "producto_id");

            migrationBuilder.CreateIndex(
                name: "ix_pedido_cliente_id_solicitud_id",
                table: "pedido",
                columns: new[] { "cliente_id", "solicitud_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_pedido_sucursal_id",
                table: "pedido",
                column: "sucursal_id");

            migrationBuilder.CreateIndex(
                name: "ix_pedido_venta_id",
                table: "pedido",
                column: "venta_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "detalle_pedido");

            migrationBuilder.DropTable(
                name: "pedido");
        }
    }
}
