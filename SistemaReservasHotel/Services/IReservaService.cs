namespace SistemaReservasHotel.Services
{
    public interface IReservaService
    {
        decimal CalcularTotalServicios(decimal precioUnitario, int cantidad);

        decimal CalcularTotalReserva(decimal precioAlojamiento, decimal totalServicios);
    }
}