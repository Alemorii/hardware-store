using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MakePc.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCategoriaBuilderFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxCantidad",
                table: "Categorias",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "OrdenPaso",
                table: "Categorias",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MaxCantidad", "OrdenPaso" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "MaxCantidad", "OrdenPaso" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "MaxCantidad", "OrdenPaso" },
                values: new object[] { 4, 3 });

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "MaxCantidad", "OrdenPaso" },
                values: new object[] { 4, 5 });

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "MaxCantidad", "OrdenPaso" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "MaxCantidad", "OrdenPaso" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "MaxCantidad", "OrdenPaso" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "MaxCantidad", "OrdenPaso" },
                values: new object[] { 1, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxCantidad",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "OrdenPaso",
                table: "Categorias");
        }
    }
}
