using Microsoft.EntityFrameworkCore;
using ReventaBoliche.Api.Models;
using ReventaBoliche.Api.Services;

namespace ReventaBoliche.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Boliche> Boliches => Set<Boliche>();
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Entrada> Entradas => Set<Entrada>();
    public DbSet<Publicacion> Publicaciones => Set<Publicacion>();
    public DbSet<Transferencia> Transferencias => Set<Transferencia>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Boliche>(e =>
        {
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.Property(x => x.Direccion).HasMaxLength(200).IsRequired();
            e.ToTable(t => t.HasCheckConstraint("CK_Boliches_Capacidad", "[Capacidad] > 0"));
        });

        b.Entity<Evento>(e =>
        {
            e.Property(x => x.Nombre).HasMaxLength(120).IsRequired();
            e.Property(x => x.PrecioOriginal).HasPrecision(18, 2);
            e.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Boliche).WithMany(x => x.Eventos)
                .HasForeignKey(x => x.BolicheId).OnDelete(DeleteBehavior.Restrict);
            e.ToTable(t => t.HasCheckConstraint("CK_Eventos_PrecioOriginal", "[PrecioOriginal] > 0"));
        });

        b.Entity<Usuario>(e =>
        {
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            e.Property(x => x.Dni).HasMaxLength(20).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(200).IsRequired();
            e.Property(x => x.Rol).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.Dni).IsUnique();
        });

        b.Entity<Entrada>(e =>
        {
            e.Property(x => x.Codigo).HasMaxLength(50).IsRequired();
            e.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => x.Codigo).IsUnique();
            e.HasIndex(x => new { x.EventoId, x.Estado });
            e.HasOne(x => x.Evento).WithMany(x => x.Entradas)
                .HasForeignKey(x => x.EventoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Propietario).WithMany(x => x.Entradas)
                .HasForeignKey(x => x.PropietarioId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Publicacion>(e =>
        {
            e.Property(x => x.PrecioReventa).HasPrecision(18, 2);
            e.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.RowVersion).IsRowVersion();
            // RN-04 también a nivel de base de datos: una sola publicación activa por entrada.
            e.HasIndex(x => x.EntradaId).IsUnique().HasFilter("[Estado] = 'Activa'");
            e.HasOne(x => x.Entrada).WithMany(x => x.Publicaciones)
                .HasForeignKey(x => x.EntradaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Vendedor).WithMany(x => x.Publicaciones)
                .HasForeignKey(x => x.VendedorId).OnDelete(DeleteBehavior.Restrict);
            e.ToTable(t => t.HasCheckConstraint("CK_Publicaciones_Precio", "[PrecioReventa] > 0"));
        });

        b.Entity<Transferencia>(e =>
        {
            e.Property(x => x.PrecioFinal).HasPrecision(18, 2);
            e.Property(x => x.CodigoNuevo).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.PublicacionId).IsUnique();
            e.HasOne(x => x.Publicacion).WithOne(x => x.Transferencia)
                .HasForeignKey<Transferencia>(x => x.PublicacionId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Comprador).WithMany(x => x.Compras)
                .HasForeignKey(x => x.CompradorId).OnDelete(DeleteBehavior.Restrict);
        });

        Seed(b);
    }

    private static void Seed(ModelBuilder b)
    {
        b.Entity<Boliche>().HasData(
            new Boliche { Id = 1, Nombre = "Boliche Aura", Direccion = "Av. San Martín 450, Santa Cruz", Capacidad = 300 },
            new Boliche { Id = 2, Nombre = "Boliche Nébula", Direccion = "Calle Libertad 120, Santa Cruz", Capacidad = 150 });

        b.Entity<Evento>().HasData(
            new Evento { Id = 1, BolicheId = 1, Nombre = "Fiesta de Bienvenida 2027", Fecha = new DateTime(2027, 2, 20, 23, 0, 0, DateTimeKind.Utc), PrecioOriginal = 80m, Estado = EstadoEvento.Programado },
            new Evento { Id = 2, BolicheId = 2, Nombre = "Noche de Carnaval", Fecha = new DateTime(2027, 3, 6, 23, 0, 0, DateTimeKind.Utc), PrecioOriginal = 60m, Estado = EstadoEvento.Programado },
            new Evento { Id = 3, BolicheId = 1, Nombre = "Panoween", Fecha = new DateTime(2026, 10, 31, 23, 0, 0, DateTimeKind.Utc), PrecioOriginal = 100m, Estado = EstadoEvento.Finalizado });

        // Contraseñas de prueba (ver README). Sal fija solo para que el dato sembrado sea determinista.
        var salSemilla = System.Text.Encoding.UTF8.GetBytes("semilla-reventa-1");
        var hashEstudiante = PasswordHasher.Hash("Demo123!", salSemilla);
        var hashAdmin = PasswordHasher.Hash("Admin123!", salSemilla);

        b.Entity<Usuario>().HasData(
            new Usuario { Id = 1, Nombre = "Ana Rojas", Email = "ana@example.com", Dni = "1000001", FechaNac = new DateOnly(2002, 5, 14), PasswordHash = hashEstudiante, Rol = Rol.Estudiante },
            new Usuario { Id = 2, Nombre = "Bruno Vaca", Email = "bruno@example.com", Dni = "1000002", FechaNac = new DateOnly(2001, 9, 3), PasswordHash = hashEstudiante, Rol = Rol.Estudiante },
            new Usuario { Id = 3, Nombre = "Carla Peña", Email = "carla@example.com", Dni = "1000003", FechaNac = new DateOnly(2003, 1, 22), PasswordHash = hashEstudiante, Rol = Rol.Estudiante },
            new Usuario { Id = 4, Nombre = "Diego Soliz", Email = "diego@example.com", Dni = "1000004", FechaNac = new DateOnly(2000, 12, 8), PasswordHash = hashEstudiante, Rol = Rol.Estudiante },
            new Usuario { Id = 5, Nombre = "Administrador", Email = "admin@example.com", Dni = "1000005", FechaNac = new DateOnly(1995, 3, 1), PasswordHash = hashAdmin, Rol = Rol.Administrador });

        b.Entity<Entrada>().HasData(
            new Entrada { Id = 1, EventoId = 1, PropietarioId = 1, Codigo = "ENT-SEED-0001", Estado = EstadoEntrada.Valida },
            new Entrada { Id = 2, EventoId = 1, PropietarioId = 1, Codigo = "ENT-SEED-0002", Estado = EstadoEntrada.EnVenta },
            new Entrada { Id = 3, EventoId = 1, PropietarioId = 2, Codigo = "ENT-SEED-0003", Estado = EstadoEntrada.Valida },
            new Entrada { Id = 4, EventoId = 1, PropietarioId = 3, Codigo = "ENT-SEED-0004", Estado = EstadoEntrada.Usada },
            new Entrada { Id = 5, EventoId = 1, PropietarioId = 2, Codigo = "ENT-SEED-0005", Estado = EstadoEntrada.Anulada },
            new Entrada { Id = 6, EventoId = 3, PropietarioId = 3, Codigo = "ENT-SEED-0006", Estado = EstadoEntrada.Valida },
            new Entrada { Id = 7, EventoId = 2, PropietarioId = 4, Codigo = "ENT-SEED-0007", Estado = EstadoEntrada.Valida });

        b.Entity<Publicacion>().HasData(
            new Publicacion { Id = 1, EntradaId = 2, VendedorId = 1, PrecioReventa = 90m, Estado = EstadoPublicacion.Activa, FechaAlta = new DateTime(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc) },
            new Publicacion { Id = 2, EntradaId = 7, VendedorId = 2, PrecioReventa = 60m, Estado = EstadoPublicacion.Vendida, FechaAlta = new DateTime(2026, 11, 2, 12, 0, 0, DateTimeKind.Utc) });

        b.Entity<Transferencia>().HasData(
            new Transferencia { Id = 1, PublicacionId = 2, CompradorId = 4, PrecioFinal = 60m, Fecha = new DateTime(2026, 11, 3, 15, 30, 0, DateTimeKind.Utc), CodigoNuevo = "ENT-SEED-0007" });
    }
}
