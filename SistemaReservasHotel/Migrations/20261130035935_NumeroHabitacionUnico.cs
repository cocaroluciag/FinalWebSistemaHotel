using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaReservasHotel.Migrations
{
    /// <inheritdoc />
    public partial class NumeroHabitacionUnico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Habitaciones_Numero",
                table: "Habitaciones",
                column: "Numero",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Habitaciones_Numero",
                table: "Habitaciones");
        }
    }
}
