using InventarioLab.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioLab.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Laboratorio> Laboratorios => Set<Laboratorio>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<Periferico> Perifericos => Set<Periferico>();
    public DbSet<Software> Software => Set<Software>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();
    public DbSet<Mantenimiento> Mantenimientos => Set<Mantenimiento>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Equipo>().HasIndex(e => e.NumeroSerie).IsUnique();
        mb.Entity<Mantenimiento>().Property(m => m.Costo).HasColumnType("decimal(10,2)");
    }
}
