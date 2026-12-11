using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaReservasHotel.Migrations
{
    /// <inheritdoc />
    public partial class EstadoReservaNombreUnico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_EstadosReserva_Nombre",
                table: "EstadosReserva",
                column: "Nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EstadosReserva_Nombre",
                table: "EstadosReserva");
        }
    }
}
