using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace parking_lot_system.Migrations
{
    /// <inheritdoc />
    public partial class SyncSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ParkingSpots",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ParkingSpots",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ParkingSpots",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.AddColumn<int>(
                name: "VehicleType",
                table: "Vehicles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FeeStrategy",
                table: "ParkingTickets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SpotType",
                table: "ParkingSpots",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "ParkingSpots",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "SpotNumber", "SpotType" },
                values: new object[] { "C-01", 1 });

            migrationBuilder.InsertData(
                table: "ParkingSpots",
                columns: new[] { "Id", "Discriminator", "FloorId", "IsOccupied", "SpotNumber", "SpotType" },
                values: new object[,]
                {
                    { 2, "LargeSpot", 1, false, "L-01", 2 },
                    { 3, "HandicappedSpot", 1, false, "H-01", 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ParkingSpots",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ParkingSpots",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "VehicleType",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "FeeStrategy",
                table: "ParkingTickets");

            migrationBuilder.DropColumn(
                name: "SpotType",
                table: "ParkingSpots");

            migrationBuilder.UpdateData(
                table: "ParkingSpots",
                keyColumn: "Id",
                keyValue: 1,
                column: "SpotNumber",
                value: "C1");

            migrationBuilder.InsertData(
                table: "ParkingSpots",
                columns: new[] { "Id", "Discriminator", "FloorId", "IsOccupied", "SpotNumber" },
                values: new object[,]
                {
                    { 2, "CompactSpot", 1, false, "C2" },
                    { 3, "LargeSpot", 1, false, "L1" },
                    { 4, "HandicappedSpot", 2, false, "H1" }
                });
        }
    }
}
