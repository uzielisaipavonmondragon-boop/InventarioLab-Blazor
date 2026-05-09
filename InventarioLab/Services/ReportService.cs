using InventarioLab.Data;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace InventarioLab.Services;

public class ReportService
{
    private readonly AppDbContext _db;
    public ReportService(AppDbContext db) => _db = db;

    public async Task<byte[]> InventarioPorLaboratorioAsync()
    {
        var labs = await _db.Laboratorios.Include(l => l.Equipos).OrderBy(l => l.Nombre).ToListAsync();
        return Document.Create(c =>
        {
            c.Page(p =>
            {
                p.Margin(30);
                p.Header().Text("Inventario por Laboratorio").FontSize(18).Bold();
                p.Content().Column(col =>
                {
                    foreach (var lab in labs)
                    {
                        col.Item().PaddingTop(10).Text(lab.Nombre).FontSize(13).Bold();
                        col.Item().Table(t =>
                        {
                            t.ColumnsDefinition(c => { c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); });
                            t.Header(h => { foreach (var s in new[] { "Tipo", "Marca", "Modelo", "Serie", "Estado" }) h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text(s).Bold(); });
                            foreach (var e in lab.Equipos)
                            {
                                t.Cell().Padding(4).Text(e.Tipo);
                                t.Cell().Padding(4).Text(e.Marca);
                                t.Cell().Padding(4).Text(e.Modelo);
                                t.Cell().Padding(4).Text(e.NumeroSerie);
                                t.Cell().Padding(4).Text(e.Estado);
                            }
                        });
                    }
                });
                p.Footer().AlignRight().Text(t => { t.Span("Generado: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm")); });
            });
        }).GeneratePdf();
    }

    public async Task<byte[]> PrestamosActivosAsync()
    {
        var data = await _db.Prestamos.Include(p => p.Equipo).Where(p => p.Estado == "activo").OrderByDescending(p => p.FechaSalida).ToListAsync();
        return Document.Create(c =>
        {
            c.Page(p =>
            {
                p.Margin(30);
                p.Header().Text("Préstamos Activos").FontSize(18).Bold();
                p.Content().Table(t =>
                {
                    t.ColumnsDefinition(c => { c.RelativeColumn(2); c.RelativeColumn(2); c.RelativeColumn(); c.RelativeColumn(); });
                    t.Header(h => { foreach (var s in new[] { "Persona", "Equipo", "Salida", "Devolución est." }) h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text(s).Bold(); });
                    foreach (var x in data)
                    {
                        t.Cell().Padding(4).Text(x.PersonaNombre);
                        t.Cell().Padding(4).Text($"{x.Equipo?.Marca} {x.Equipo?.Modelo} ({x.Equipo?.NumeroSerie})");
                        t.Cell().Padding(4).Text(x.FechaSalida.ToString("yyyy-MM-dd"));
                        t.Cell().Padding(4).Text(x.FechaDevolucionEstimada?.ToString("yyyy-MM-dd") ?? "-");
                    }
                });
            });
        }).GeneratePdf();
    }

    public async Task<byte[]> HistorialMantenimientosAsync()
    {
        var data = await _db.Mantenimientos.Include(m => m.Equipo).OrderByDescending(m => m.Fecha).ToListAsync();
        return Document.Create(c =>
        {
            c.Page(p =>
            {
                p.Margin(30);
                p.Header().Text("Histórico de Mantenimientos").FontSize(18).Bold();
                p.Content().Table(t =>
                {
                    t.ColumnsDefinition(c => { c.RelativeColumn(); c.RelativeColumn(2); c.RelativeColumn(); c.RelativeColumn(); c.RelativeColumn(); });
                    t.Header(h => { foreach (var s in new[] { "Fecha", "Equipo", "Tipo", "Técnico", "Costo" }) h.Cell().Background(Colors.Grey.Lighten2).Padding(4).Text(s).Bold(); });
                    foreach (var m in data)
                    {
                        t.Cell().Padding(4).Text(m.Fecha.ToString("yyyy-MM-dd"));
                        t.Cell().Padding(4).Text($"{m.Equipo?.Marca} {m.Equipo?.Modelo}");
                        t.Cell().Padding(4).Text(m.Tipo);
                        t.Cell().Padding(4).Text(m.Tecnico ?? "-");
                        t.Cell().Padding(4).Text(m.Costo?.ToString("C") ?? "-");
                    }
                });
                p.Footer().AlignRight().Text("Total: " + data.Sum(x => x.Costo ?? 0).ToString("C"));
            });
        }).GeneratePdf();
    }
}
