using System;
using System.Collections.Generic;

namespace clase14.Models;

public partial class Vehiculo
{
    public int Id { get; set; }

    public string? Marca { get; set; }

    public string? Modelo { get; set; }

    public string Patente { get; set; } = null!;

    public string? Estado { get; set; }

    public virtual ICollection<Arriendo> Arriendos { get; set; } = new List<Arriendo>();
}
