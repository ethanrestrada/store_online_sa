using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class IntegrityConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_inventario_producto_producto_id",
                table: "inventario");

            migrationBuilder.CreateIndex(
                name: "ix_usuario_nombre_usuario",
                table: "usuario",
                column: "nombre_usuario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_producto_sku",
                table: "producto",
                column: "sku",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_inventario_stock_nonnegative",
                table: "inventario",
                sql: "stock >= 0");

            migrationBuilder.CreateIndex(
                name: "ix_cliente_nombre_usuario",
                table: "cliente",
                column: "nombre_usuario",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_inventario_productos_producto_id",
                table: "inventario",
                column: "producto_id",
                principalTable: "producto",
                principalColumn: "producto_id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_inventario_productos_producto_id",
                table: "inventario");

            migrationBuilder.DropIndex(
                name: "ix_usuario_nombre_usuario",
                table: "usuario");

            migrationBuilder.DropIndex(
                name: "ix_producto_sku",
                table: "producto");

            migrationBuilder.DropCheckConstraint(
                name: "ck_inventario_stock_nonnegative",
                table: "inventario");

            migrationBuilder.DropIndex(
                name: "ix_cliente_nombre_usuario",
                table: "cliente");

            migrationBuilder.AddForeignKey(
                name: "fk_inventario_producto_producto_id",
                table: "inventario",
                column: "producto_id",
                principalTable: "producto",
                principalColumn: "producto_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
