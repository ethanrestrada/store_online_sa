using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class AllowBranchlessLegacyCarts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Older databases retain this unmapped column and its foreign key.
            // Carts belong to a customer; a branch is chosen when quoting/ordering.
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_schema = current_schema()
                          AND table_name = 'carrito'
                          AND column_name = 'sucursal_id'
                    ) THEN
                        ALTER TABLE carrito ALTER COLUMN sucursal_id DROP NOT NULL;
                    END IF;
                END $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Do not restore NOT NULL: new carts legitimately have no branch,
            // and fresh databases never had this legacy column.
        }
    }
}
