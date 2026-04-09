namespace SistemaComercial.Application.Features.Inventario.Services;

public class CostoPromedioService
{
    /// <summary>
    /// Costo Promedio Ponderado (CPP)
    /// Nuevo CPP = ((Stock actual × CPP actual) + (Cant. entrante × Costo entrante))
    ///              / (Stock actual + Cant. entrante)
    /// </summary>
    public decimal CalcularNuevoCPP(
        decimal stockActual,
        decimal costoPromedioActual,
        decimal cantidadEntrante,
        decimal costoEntrante)
    {
        var totalUnidades = stockActual + cantidadEntrante;
        if (totalUnidades <= 0) return costoEntrante;

        return ((stockActual * costoPromedioActual) + (cantidadEntrante * costoEntrante))
               / totalUnidades;
    }
}