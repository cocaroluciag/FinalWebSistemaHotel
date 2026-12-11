namespace SistemaReservasHotel.Services
{
    public class ReservaService : IReservaService
    {
        public decimal CalcularTotalServicios(decimal precioUnitario, int cantidad)
        {
            return precioUnitario * cantidad;
        }

        public decimal CalcularTotalReserva(decimal precioAlojamiento, decimal totalServicios)
        {
            return precioAlojamiento + totalServicios;
        }
    }
}