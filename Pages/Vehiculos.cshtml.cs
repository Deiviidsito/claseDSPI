using System.ComponentModel.DataAnnotations;
using clase14.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace clase14.Pages;

public class VehiculosModel : PageModel
{
    private readonly AppDbContext _context;

    public VehiculosModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Vehiculo> Vehiculos { get; private set; } = new();

    [BindProperty]
    public NuevoVehiculoInput NuevoVehiculo { get; set; } = new();

    public async Task OnGetAsync()
    {
        await CargarVehiculosAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CargarVehiculosAsync();
            return Page();
        }

        var vehiculo = new Vehiculo
        {
            Marca = NuevoVehiculo.Marca,
            Modelo = NuevoVehiculo.Modelo,
            Patente = NuevoVehiculo.Patente,
            Estado = NuevoVehiculo.Estado
        };

        _context.Vehiculos.Add(vehiculo);
        await _context.SaveChangesAsync();

        return RedirectToPage();
    }

    private async Task CargarVehiculosAsync()
    {
        Vehiculos = await _context.Vehiculos
            .AsNoTracking()
            .OrderBy(v => v.Id)
            .ToListAsync();
    }

    public class NuevoVehiculoInput
    {
        [StringLength(100)]
        public string? Marca { get; set; }

        [StringLength(100)]
        public string? Modelo { get; set; }

        [Required]
        [StringLength(100)]
        public string Patente { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Estado { get; set; }
    }
}
