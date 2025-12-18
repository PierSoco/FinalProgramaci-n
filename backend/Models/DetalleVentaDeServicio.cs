namespace ParcialProgramacion.Api.Models;

public class DetalleVentaDeServicio
{
    public int IdDetalle { get; set; }
    public int IdVenta { get; set; }
    public VentaDeServicio? Venta { get; set; }
    public int IdTipoDeCorte { get; set; }
    public TipoDeCorte? TipoDeCorte { get; set; }
    public int Cantidad { get; set; }
    public decimal Precio { get; set; }
}
