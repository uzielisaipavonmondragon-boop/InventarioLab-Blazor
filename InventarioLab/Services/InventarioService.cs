using InventarioLab.Data;
using InventarioLab.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioLab.Services;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);
}

public class InventarioService
{
    private readonly AppDbContext _db;
    public InventarioService(AppDbContext db) => _db = db;

    // EQUIPOS
    public async Task<PagedResult<Equipo>> GetEquiposAsync(string? q, int page = 1, int pageSize = 10)
    {
        var query = _db.Equipos.Include(e => e.Laboratorio).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.ToLower();
            query = query.Where(e => e.Marca.ToLower().Contains(q) || e.Modelo.ToLower().Contains(q)
                || e.NumeroSerie.ToLower().Contains(q) || (e.Laboratorio != null && e.Laboratorio.Nombre.ToLower().Contains(q)));
        }
        var total = await query.CountAsync();
        var items = await query.OrderBy(e => e.Marca).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<Equipo> { Items = items, Total = total, Page = page, PageSize = pageSize };
    }
    public Task<Equipo?> GetEquipoAsync(int id) => _db.Equipos.FindAsync(id).AsTask();
    public async Task SaveEquipoAsync(Equipo e) { if (e.Id == 0) _db.Equipos.Add(e); else _db.Equipos.Update(e); await _db.SaveChangesAsync(); }
    public async Task DeleteEquipoAsync(int id) { var e = await _db.Equipos.FindAsync(id); if (e != null) { _db.Equipos.Remove(e); await _db.SaveChangesAsync(); } }

    // LABORATORIOS
    public Task<List<Laboratorio>> GetLaboratoriosAsync() => _db.Laboratorios.OrderBy(l => l.Nombre).ToListAsync();
    public async Task<PagedResult<Laboratorio>> GetLaboratoriosPagedAsync(string? q, int page = 1, int pageSize = 10)
    {
        var query = _db.Laboratorios.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) { q = q.ToLower(); query = query.Where(l => l.Nombre.ToLower().Contains(q) || (l.Area ?? "").ToLower().Contains(q)); }
        var total = await query.CountAsync();
        var items = await query.OrderBy(l => l.Nombre).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<Laboratorio> { Items = items, Total = total, Page = page, PageSize = pageSize };
    }
    public async Task SaveLaboratorioAsync(Laboratorio l) { if (l.Id == 0) _db.Laboratorios.Add(l); else _db.Laboratorios.Update(l); await _db.SaveChangesAsync(); }
    public async Task DeleteLaboratorioAsync(int id) { var l = await _db.Laboratorios.FindAsync(id); if (l != null) { _db.Laboratorios.Remove(l); await _db.SaveChangesAsync(); } }

    // PERIFERICOS
    public async Task<PagedResult<Periferico>> GetPerifericosAsync(string? q, int page = 1, int pageSize = 10)
    {
        var query = _db.Perifericos.Include(p => p.Laboratorio).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) { q = q.ToLower(); query = query.Where(p => p.Tipo.ToLower().Contains(q) || (p.Marca ?? "").ToLower().Contains(q)); }
        var total = await query.CountAsync();
        var items = await query.OrderBy(p => p.Tipo).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<Periferico> { Items = items, Total = total, Page = page, PageSize = pageSize };
    }
    public async Task SavePerifericoAsync(Periferico p) { if (p.Id == 0) _db.Perifericos.Add(p); else _db.Perifericos.Update(p); await _db.SaveChangesAsync(); }
    public async Task DeletePerifericoAsync(int id) { var p = await _db.Perifericos.FindAsync(id); if (p != null) { _db.Perifericos.Remove(p); await _db.SaveChangesAsync(); } }

    // SOFTWARE
    public async Task<PagedResult<Software>> GetSoftwareAsync(string? q, int page = 1, int pageSize = 10)
    {
        var query = _db.Software.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) { q = q.ToLower(); query = query.Where(s => s.Nombre.ToLower().Contains(q)); }
        var total = await query.CountAsync();
        var items = await query.OrderBy(s => s.Nombre).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<Software> { Items = items, Total = total, Page = page, PageSize = pageSize };
    }
    public async Task SaveSoftwareAsync(Software s) { if (s.Id == 0) _db.Software.Add(s); else _db.Software.Update(s); await _db.SaveChangesAsync(); }
    public async Task DeleteSoftwareAsync(int id) { var s = await _db.Software.FindAsync(id); if (s != null) { _db.Software.Remove(s); await _db.SaveChangesAsync(); } }

    // PRESTAMOS
    public async Task<PagedResult<Prestamo>> GetPrestamosAsync(string? q, int page = 1, int pageSize = 10)
    {
        var query = _db.Prestamos.Include(p => p.Equipo).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) { q = q.ToLower(); query = query.Where(p => p.PersonaNombre.ToLower().Contains(q) || (p.Equipo != null && p.Equipo.NumeroSerie.ToLower().Contains(q))); }
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(p => p.FechaSalida).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<Prestamo> { Items = items, Total = total, Page = page, PageSize = pageSize };
    }
    public async Task SavePrestamoAsync(Prestamo p)
    {
        if (p.Id == 0) { _db.Prestamos.Add(p); var eq = await _db.Equipos.FindAsync(p.EquipoId); if (eq != null) eq.Estado = "prestado"; }
        else _db.Prestamos.Update(p);
        await _db.SaveChangesAsync();
    }
    public async Task DevolverAsync(int id)
    {
        var p = await _db.Prestamos.Include(x => x.Equipo).FirstOrDefaultAsync(x => x.Id == id);
        if (p == null) return;
        p.Estado = "devuelto"; p.FechaDevolucionReal = DateTime.Today;
        if (p.Equipo != null) p.Equipo.Estado = "operativo";
        await _db.SaveChangesAsync();
    }
    public async Task DeletePrestamoAsync(int id) { var p = await _db.Prestamos.FindAsync(id); if (p != null) { _db.Prestamos.Remove(p); await _db.SaveChangesAsync(); } }

    // MANTENIMIENTOS
    public async Task<PagedResult<Mantenimiento>> GetMantenimientosAsync(string? q, int page = 1, int pageSize = 10)
    {
        var query = _db.Mantenimientos.Include(m => m.Equipo).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q)) { q = q.ToLower(); query = query.Where(m => (m.Tecnico ?? "").ToLower().Contains(q) || (m.Equipo != null && m.Equipo.NumeroSerie.ToLower().Contains(q))); }
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(m => m.Fecha).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PagedResult<Mantenimiento> { Items = items, Total = total, Page = page, PageSize = pageSize };
    }
    public async Task SaveMantenimientoAsync(Mantenimiento m) { if (m.Id == 0) _db.Mantenimientos.Add(m); else _db.Mantenimientos.Update(m); await _db.SaveChangesAsync(); }
    public async Task DeleteMantenimientoAsync(int id) { var m = await _db.Mantenimientos.FindAsync(id); if (m != null) { _db.Mantenimientos.Remove(m); await _db.SaveChangesAsync(); } }

    // DASHBOARD
    public async Task<Dictionary<string, int>> GetStatsAsync()
    {
        var eq = await _db.Equipos.ToListAsync();
        var pr = await _db.Prestamos.ToListAsync();
        var mn = await _db.Mantenimientos.ToListAsync();
        return new Dictionary<string, int>
        {
            ["total"] = eq.Count,
            ["operativos"] = eq.Count(e => e.Estado == "operativo"),
            ["mantenimiento"] = eq.Count(e => e.Estado == "mantenimiento"),
            ["prestados"] = eq.Count(e => e.Estado == "prestado"),
            ["prestamosActivos"] = pr.Count(p => p.Estado == "activo"),
            ["mantPendientes"] = mn.Count(m => m.Estado != "realizado"),
            ["laboratorios"] = await _db.Laboratorios.CountAsync(),
        };
    }
}
