using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaReservasHotel.Migrations
{
    public partial class CrearProcedimientoReservas : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_ObtenerReservas
                AS
                BEGIN
                    SELECT
                        r.Id,
                        r.FechaIngreso,
                        r.FechaSalida,
                        r.CantidadHuespedes,
                        r.PrecioTotal,
                        r.Observaciones,
                        h.Numero AS NumeroHabitacion,
                        e.Nombre AS EstadoReserva,
                        u.Email AS EmailUsuario
                    FROM Reservas r
                    INNER JOIN Habitaciones h
                        ON r.HabitacionId = h.Id
                    INNER JOIN EstadosReserva e
                        ON r.EstadoReservaId = e.Id
                    INNER JOIN AspNetUsers u
                        ON r.UsuarioId = u.Id
                    ORDER BY r.FechaIngreso DESC;
                END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DROP PROCEDURE IF EXISTS sp_ObtenerReservas;
            ");
        }
    }
}