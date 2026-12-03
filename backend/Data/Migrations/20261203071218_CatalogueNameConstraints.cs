using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class CatalogueNameConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_promocion_nombre",
                table: "promocion",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_marca_nombre",
                table: "marca",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_categoria_producto_nombre",
                table: "categoria_producto",
                column: "nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_promocion_nombre",
                table: "promocion");

            migrationBuilder.DropIndex(
                name: "ix_marca_nombre",
                table: "marca");

            migrationBuilder.DropIndex(
                name: "ix_categoria_producto_nombre",
                table: "categoria_producto");
        }
    }
}
