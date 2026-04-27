using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Parcial_tienda.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarMarcaProducto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Marca",
                table: "Producto",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Marca",
                table: "Producto");
        }
    }
}
