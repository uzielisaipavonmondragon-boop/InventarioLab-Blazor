using System.ComponentModel.DataAnnotations;

namespace InventarioLab.Models;

public class Laboratorio
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Nombre { get; set; } = "";
    public string? Ubicacion { get; set; }
    public string? Area { get; set; }
    public string? Responsable { get; set; }
    public int? Capacidad { get; set; }
    public List<Equipo> Equipos { get; set; } = new();
}

public class Equipo
{
    public int Id { get; set; }
    [Required] public string Tipo { get; set; } = "PC"; // PC, Laptop, Impresora, Proyector
    [Required] public string Marca { get; set; } = "";
    [Required] public string Modelo { get; set; } = "";
    [Required] public string NumeroSerie { get; set; } = "";
    public string Estado { get; set; } = "operativo"; // operativo, mantenimiento, prestado, baja
    public string? Cpu { get; set; }
    public string? Ram { get; set; }
    public string? Almacenamiento { get; set; }
    public string? SistemaOperativo { get; set; }
    public DateTime? FechaAdquisicion { get; set; }
    public int? LaboratorioId { get; set; }
    public Laboratorio? Laboratorio { get; set; }
}

public class Periferico
{
    public int Id { get; set; }
    [Required] public string Tipo { get; set; } = ""; // Teclado, Mouse, Monitor...
    public string? Marca { get; set; }
    public string? Modelo { get; set; }
    public string? NumeroSerie { get; set; }
    public int Cantidad { get; set; } = 1;
    public string Estado { get; set; } = "operativo";
    public int? LaboratorioId { get; set; }
    public Laboratorio? Laboratorio { get; set; }
}

public class Software
{
    public int Id { get; set; }
    [Required] public string Nombre { get; set; } = "";
    public string? Version { get; set; }
    public string? Licencia { get; set; } // libre, propietaria
    public DateTime? Vencimiento { get; set; }
}

public class Prestamo
{
    public int Id { get; set; }
    public int EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
    [Required] public string PersonaNombre { get; set; } = "";
    public string? PersonaIdentificacion { get; set; }
    public string? PersonaContacto { get; set; }
    public string? Motivo { get; set; }
    public DateTime FechaSalida { get; set; } = DateTime.Today;
    public DateTime? FechaDevolucionEstimada { get; set; }
    public DateTime? FechaDevolucionReal { get; set; }
    public string Estado { get; set; } = "activo"; // activo, devuelto
    public string? Observaciones { get; set; }
}

public class Mantenimiento
{
    public int Id { get; set; }
    public int EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
    public string Tipo { get; set; } = "preventivo"; // preventivo, correctivo
    public DateTime Fecha { get; set; } = DateTime.Today;
    public string? Tecnico { get; set; }
    public string? Descripcion { get; set; }
    public decimal? Costo { get; set; }
    public string Estado { get; set; } = "realizado"; // programado, realizado, vencido
    public DateTime? ProximoMantenimiento { get; set; }
}
