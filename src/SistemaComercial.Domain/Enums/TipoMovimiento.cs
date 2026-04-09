namespace SistemaComercial.Domain.Enums;

public enum TipoMovimiento
{
    EntradaCompra = 1,
    SalidaVenta = 2,
    AjustePositivo = 3,
    AjusteNegativo = 4,
    TransferenciaEntrada = 5,
    TransferenciaSalida = 6,
    DevolucionEntrada = 7,
    DevolucionSalida = 8,
    Perdida = 9,
    InventarioInicial = 10
}