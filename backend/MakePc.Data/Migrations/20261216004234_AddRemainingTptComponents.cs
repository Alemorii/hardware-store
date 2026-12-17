using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MakePc.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRemainingTptComponents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Almacenamientos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    CapacidadGb = table.Column<int>(type: "integer", nullable: false),
                    LecturaMbS = table.Column<int>(type: "integer", nullable: true),
                    EscrituraMbS = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Almacenamientos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Almacenamientos_Productos_Id",
                        column: x => x.Id,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Fuentes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    PotenciaWatts = table.Column<int>(type: "integer", nullable: false),
                    Certificacion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Modular = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fuentes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fuentes_Productos_Id",
                        column: x => x.Id,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Gabinetes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    FactorFormaMaximo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    MaxLongitudGpuMm = table.Column<int>(type: "integer", nullable: false),
                    IncluyeVentiladores = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gabinetes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gabinetes_Productos_Id",
                        column: x => x.Id,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlacasDeVideo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    VramGb = table.Column<int>(type: "integer", nullable: false),
                    LongitudMm = table.Column<int>(type: "integer", nullable: false),
                    TdpWatts = table.Column<int>(type: "integer", nullable: false),
                    Chipset = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlacasDeVideo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlacasDeVideo_Productos_Id",
                        column: x => x.Id,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Almacenamientos");

            migrationBuilder.DropTable(
                name: "Fuentes");

            migrationBuilder.DropTable(
                name: "Gabinetes");

            migrationBuilder.DropTable(
                name: "PlacasDeVideo");
        }
    }
}
