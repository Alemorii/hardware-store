using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MakePc.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTptCoreComponents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MemoriasRam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    CapacidadGb = table.Column<int>(type: "integer", nullable: false),
                    Modulos = table.Column<int>(type: "integer", nullable: false),
                    FrecuenciaMhz = table.Column<int>(type: "integer", nullable: false),
                    LatenciaCl = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemoriasRam", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemoriasRam_Productos_Id",
                        column: x => x.Id,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Motherboards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Socket = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    TipoMemoria = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    FactorForma = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    SlotsRam = table.Column<int>(type: "integer", nullable: false),
                    MaxRamGb = table.Column<int>(type: "integer", nullable: false),
                    SlotsM2 = table.Column<int>(type: "integer", nullable: false),
                    Chipset = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Motherboards", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Motherboards_Productos_Id",
                        column: x => x.Id,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Procesadores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Socket = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Nucleos = table.Column<int>(type: "integer", nullable: false),
                    Hilos = table.Column<int>(type: "integer", nullable: false),
                    FrecuenciaBaseGhz = table.Column<decimal>(type: "numeric(4,2)", nullable: false),
                    FrecuenciaBoostGhz = table.Column<decimal>(type: "numeric(4,2)", nullable: false),
                    TdpWatts = table.Column<int>(type: "integer", nullable: false),
                    GraficosIntegrados = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Procesadores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Procesadores_Productos_Id",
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
                name: "MemoriasRam");

            migrationBuilder.DropTable(
                name: "Motherboards");

            migrationBuilder.DropTable(
                name: "Procesadores");
        }
    }
}
