using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SistemaReservasHotel.Migrations
{
    /// <inheritdoc />
    public partial class CargaDatosIniciales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "PrecioPorNoche",
                table: "TiposHabitacion",
                type: "decimal(12,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.InsertData(
                table: "EstadosReserva",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Reserva pendiente de confirmación", "Pendiente" },
                    { 2, "Reserva confirmada", "Confirmada" },
                    { 3, "Reserva cancelada", "Cancelada" },
                    { 4, "Reserva finalizada", "Finalizada" }
                });

            migrationBuilder.InsertData(
                table: "TiposHabitacion",
                columns: new[] { "Id", "Capacidad", "Descripcion", "Nombre", "PrecioPorNoche" },
                values: new object[,]
                {
                    { 1, 1, "Habitación para una persona", "Simple", 25000m },
                    { 2, 2, "Habitación para dos personas", "Doble", 40000m },
                    { 3, 4, "Habitación amplia con servicios especiales", "Suite", 70000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EstadosReserva",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EstadosReserva",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "EstadosReserva",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "EstadosReserva",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TiposHabitacion",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TiposHabitacion",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TiposHabitacion",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AlterColumn<decimal>(
                name: "PrecioPorNoche",
                table: "TiposHabitacion",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,2)");
        }
    }
}
