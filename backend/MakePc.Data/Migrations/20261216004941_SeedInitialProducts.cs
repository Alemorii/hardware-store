using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MakePc.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "Cantidad", "CategoriaId", "ImagenUrl", "MarcaId", "Modelo", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, 10, 1, null, 1, "100-100000065BOX", "AMD Ryzen 5 5600X", 149.99m },
                    { 2, 10, 1, null, 1, "100-100001015BOX", "AMD Ryzen 5 7600", 219.99m },
                    { 3, 10, 1, null, 2, "BX8071514700K", "Intel Core i7-14700K", 399.99m },
                    { 4, 10, 5, null, 5, "B550M-PRO-VDH", "MSI B550M PRO-VDH", 119.99m },
                    { 5, 10, 5, null, 6, "B760M-DS3H", "Gigabyte B760M DS3H", 139.99m },
                    { 6, 10, 5, null, 4, "ROG-STRIX-B650E-F", "ASUS ROG STRIX B650E-F", 259.99m },
                    { 7, 10, 3, null, 7, "CMK16GX4M2B3200C16", "Corsair Vengeance LPX 16GB (2x8GB) DDR4", 44.99m },
                    { 8, 10, 3, null, 8, "KF556C36BBE-16", "Kingston Fury Beast 16GB (1x16GB) DDR5", 59.99m },
                    { 9, 10, 3, null, 7, "CMK32GX5M2B6000C30", "Corsair Vengeance 32GB (2x16GB) DDR5", 114.99m },
                    { 10, 10, 2, null, 5, "RTX-4060-VENTUS-2X-8G", "MSI GeForce RTX 4060 Ventus 2X", 299.99m },
                    { 11, 10, 2, null, 4, "DUAL-RX7800XT-O16G", "ASUS Dual Radeon RX 7800 XT", 499.99m },
                    { 12, 10, 2, null, 6, "GV-N408SGAMING-OC-16GD", "Gigabyte GeForce RTX 4080 SUPER Gaming OC", 1049.99m },
                    { 13, 10, 4, null, 10, "WD10EZEX", "WD Blue 1TB HDD", 49.99m },
                    { 14, 10, 4, null, 8, "SA400S37/960G", "Kingston A400 960GB SATA SSD", 59.99m },
                    { 15, 10, 4, null, 9, "MZ-V9P2T0B", "Samsung 990 PRO 2TB NVMe", 169.99m },
                    { 16, 10, 6, null, 11, "MPE-5501-ACAAB", "Cooler Master MWE 550W Bronze", 54.99m },
                    { 17, 10, 6, null, 7, "CP-9020262", "Corsair RM750e 750W Gold", 99.99m },
                    { 18, 10, 6, null, 5, "MPG-A1000G-PCIE5", "MSI MPG A1000G 1000W Gold", 169.99m },
                    { 19, 10, 7, null, 11, "MCB-Q300L-KANN-S00", "Cooler Master MasterBox Q300L", 49.99m },
                    { 20, 10, 7, null, 7, "CC-9011200-WW", "Corsair 4000D Airflow", 94.99m },
                    { 21, 10, 7, null, 5, "MAG-PANO-100R-PZ", "MSI MAG PANO 100R PZ", 139.99m },
                    { 22, 10, 8, null, 12, "910-005790", "Logitech G203 Lightsync", 29.99m },
                    { 23, 10, 8, null, 7, "CA-9011235-NA", "Corsair HS80 RGB Wireless", 149.99m },
                    { 24, 10, 8, null, 12, "910-006628", "Logitech G Pro X Superlight 2", 159.99m }
                });

            migrationBuilder.InsertData(
                table: "Almacenamientos",
                columns: new[] { "Id", "CapacidadGb", "EscrituraMbS", "LecturaMbS", "Tipo" },
                values: new object[,]
                {
                    { 13, 1000, 150, 150, "Hdd" },
                    { 14, 960, 450, 500, "SataSsd" },
                    { 15, 2000, 6900, 7450, "NVMe" }
                });

            migrationBuilder.InsertData(
                table: "Fuentes",
                columns: new[] { "Id", "Certificacion", "Modular", "PotenciaWatts" },
                values: new object[,]
                {
                    { 16, "80 Plus Bronze", false, 550 },
                    { 17, "80 Plus Gold", true, 750 },
                    { 18, "80 Plus Gold", true, 1000 }
                });

            migrationBuilder.InsertData(
                table: "Gabinetes",
                columns: new[] { "Id", "FactorFormaMaximo", "IncluyeVentiladores", "MaxLongitudGpuMm" },
                values: new object[,]
                {
                    { 19, "MicroATX", true, 310 },
                    { 20, "ATX", true, 360 },
                    { 21, "EATX", true, 380 }
                });

            migrationBuilder.InsertData(
                table: "MemoriasRam",
                columns: new[] { "Id", "CapacidadGb", "FrecuenciaMhz", "LatenciaCl", "Modulos", "Tipo" },
                values: new object[,]
                {
                    { 7, 16, 3200, 16, 2, "DDR4" },
                    { 8, 16, 5600, 36, 1, "DDR5" },
                    { 9, 32, 6000, 30, 2, "DDR5" }
                });

            migrationBuilder.InsertData(
                table: "Motherboards",
                columns: new[] { "Id", "Chipset", "FactorForma", "MaxRamGb", "SlotsM2", "SlotsRam", "Socket", "TipoMemoria" },
                values: new object[,]
                {
                    { 4, "B550", "MicroATX", 128, 2, 4, "AM4", "DDR4" },
                    { 5, "B760", "MicroATX", 192, 2, 4, "LGA1700", "DDR5" },
                    { 6, "B650E", "ATX", 128, 3, 4, "AM5", "DDR5" }
                });

            migrationBuilder.InsertData(
                table: "PlacasDeVideo",
                columns: new[] { "Id", "Chipset", "LongitudMm", "TdpWatts", "VramGb" },
                values: new object[,]
                {
                    { 10, "RTX 4060", 199, 115, 8 },
                    { 11, "RX 7800 XT", 280, 263, 16 },
                    { 12, "RTX 4080 SUPER", 342, 320, 16 }
                });

            migrationBuilder.InsertData(
                table: "Procesadores",
                columns: new[] { "Id", "FrecuenciaBaseGhz", "FrecuenciaBoostGhz", "GraficosIntegrados", "Hilos", "Nucleos", "Socket", "TdpWatts" },
                values: new object[,]
                {
                    { 1, 3.70m, 4.60m, false, 12, 6, "AM4", 65 },
                    { 2, 3.80m, 5.10m, true, 12, 6, "AM5", 65 },
                    { 3, 3.40m, 5.60m, true, 28, 20, "LGA1700", 125 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Almacenamientos",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Almacenamientos",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Almacenamientos",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Fuentes",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Fuentes",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Fuentes",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Gabinetes",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Gabinetes",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Gabinetes",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "MemoriasRam",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MemoriasRam",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MemoriasRam",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Motherboards",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Motherboards",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Motherboards",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "PlacasDeVideo",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "PlacasDeVideo",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "PlacasDeVideo",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Procesadores",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Procesadores",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Procesadores",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 21);
        }
    }
}
