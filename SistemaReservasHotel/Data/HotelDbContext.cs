using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SistemaReservasHotel.Models;

namespace SistemaReservasHotel.Data
{
    public class HotelDbContext : IdentityDbContext<ApplicationUser>
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options)
            : base(options)
        {
        }

        public DbSet<TipoHabitacion> TiposHabitacion { get; set; }
        public DbSet<Habitacion> Habitaciones { get; set; }
        public DbSet<EstadoReserva> EstadosReserva { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<ReservaServicio> ReservasServicios { get; set; }
        public DbSet<ReservaReporte> ReservasReporte { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Configuración del modelo sin clave para el Stored Procedure
            builder.Entity<ReservaReporte>().HasNoKey();

            // Evitar números de habitación duplicados
            builder.Entity<Habitacion>()
                .HasIndex(h => h.Numero)
                .IsUnique();

            // Evitar nombres de estados duplicados
            builder.Entity<EstadoReserva>()
                .HasIndex(e => e.Nombre)
                .IsUnique();

            // DATA SEEDING: tipos de habitación
            builder.Entity<TipoHabitacion>().HasData(
                new TipoHabitacion
                {
                    Id = 1,
                    Nombre = "Simple",
                    Descripcion = "Habitación para una persona",
                    Capacidad = 1,
                    PrecioPorNoche = 25000
                },
                new TipoHabitacion
                {
                    Id = 2,
                    Nombre = "Doble",
                    Descripcion = "Habitación para dos personas",
                    Capacidad = 2,
                    PrecioPorNoche = 40000
                },
                new TipoHabitacion
                {
                    Id = 3,
                    Nombre = "Suite",
                    Descripcion = "Habitación amplia con servicios especiales",
                    Capacidad = 4,
                    PrecioPorNoche = 70000
                }
            );

            // DATA SEEDING: estados de reserva
            builder.Entity<EstadoReserva>().HasData(
                new EstadoReserva
                {
                    Id = 1,
                    Nombre = "Pendiente",
                    Descripcion = "Reserva pendiente de confirmación"
                },
                new EstadoReserva
                {
                    Id = 2,
                    Nombre = "Confirmada",
                    Descripcion = "Reserva confirmada"
                },
                new EstadoReserva
                {
                    Id = 3,
                    Nombre = "Cancelada",
                    Descripcion = "Reserva cancelada"
                },
                new EstadoReserva
                {
                    Id = 4,
                    Nombre = "Finalizada",
                    Descripcion = "Reserva finalizada"
                }
            );

            // Relaciones entre entidades

            builder.Entity<TipoHabitacion>()
                .HasMany(t => t.Habitaciones)
                .WithOne(h => h.TipoHabitacion)
                .HasForeignKey(h => h.TipoHabitacionId);

            builder.Entity<Reserva>()
                .HasOne(r => r.Habitacion)
                .WithMany()
                .HasForeignKey(r => r.HabitacionId);

            builder.Entity<Reserva>()
                .HasOne(r => r.EstadoReserva)
                .WithMany()
                .HasForeignKey(r => r.EstadoReservaId);

            builder.Entity<Reserva>()
                .HasOne(r => r.Usuario)
                .WithMany()
                .HasForeignKey(r => r.UsuarioId);

            builder.Entity<Pago>()
                .HasOne(p => p.Reserva)
                .WithMany()
                .HasForeignKey(p => p.ReservaId);

            builder.Entity<ReservaServicio>()
                .HasOne(rs => rs.Reserva)
                .WithMany()
                .HasForeignKey(rs => rs.ReservaId);

            builder.Entity<ReservaServicio>()
                .HasOne(rs => rs.Servicio)
                .WithMany()
                .HasForeignKey(rs => rs.ServicioId);
        }
    }
}