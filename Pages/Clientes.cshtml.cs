using System.ComponentModel.DataAnnotations;
using clase14.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace clase14.Pages;

public class ClientesModel : PageModel
{
    private readonly AppDbContext _context;

    public ClientesModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Cliente> Clientes { get; private set; } = new();

    [BindProperty]
    public NuevoClienteInput NuevoCliente { get; set; } = new();

    public async Task OnGetAsync()
    {
        await CargarClientesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CargarClientesAsync();
            return Page();
        }

        var cliente = new Cliente
        {
            Nombre = NuevoCliente.Nombre,
            Apellido = NuevoCliente.Apellido,
            Direccion = NuevoCliente.Direccion
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return RedirectToPage();
    }

    private async Task CargarClientesAsync()
    {
        Clientes = await _context.Clientes
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();
    }

    public class NuevoClienteInput
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Direccion { get; set; }
    }
}
