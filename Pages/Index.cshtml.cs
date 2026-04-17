using clase14.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace clase14.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Cliente> Clientes { get; private set; } = new();

    public List<Vehiculo> Vehiculos { get; private set; } = new();

    public List<Arriendo> Arriendos { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Clientes = await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();

        Vehiculos = await _context.Vehiculos
            .AsNoTracking()
            .OrderBy(v => v.Id)
            .ToListAsync();

        Arriendos = await _context.Arriendos
            .AsNoTracking()
            .Include(a => a.IdClienteNavigation)
            .Include(a => a.IdVehiculoNavigation)
            .OrderBy(a => a.Id)
            .ToListAsync();
    }
}
