using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MakePc.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddArmados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Armados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: "Mi PC"),
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Armados", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ArmadosProductos",
                columns: table => new
                {
                    ArmadoId = table.Column<int>(type: "integer", nullable: false),
                    ProductoId = table.Column<int>(type: "integer", nullable: false),
                    Cantidad = table.Column<int>(type: "integer", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArmadosProductos", x => new { x.ArmadoId, x.ProductoId });
                    table.ForeignKey(
                        name: "FK_ArmadosProductos_Armados_ArmadoId",
                        column: x => x.ArmadoId,
                        principalTable: "Armados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArmadosProductos_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Armados_UserId",
                table: "Armados",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ArmadosProductos_ProductoId",
                table: "ArmadosProductos",
                column: "ProductoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArmadosProductos");

            migrationBuilder.DropTable(
                name: "Armados");
        }
    }
}
