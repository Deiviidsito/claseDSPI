using System;
using System.Collections.Generic;

namespace clase14.Models;

public partial class Arriendo
{
    public int Id { get; set; }

    public int IdCliente { get; set; }

    public int IdVehiculo { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string EstadoArriendo { get; set; } = null!;

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Vehiculo IdVehiculoNavigation { get; set; } = null!;
}
