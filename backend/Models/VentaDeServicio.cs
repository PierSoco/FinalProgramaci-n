namespace ParcialProgramacion.Api.Models;

public class VentaDeServicio
{
    public int IdVenta { get; set; }
    public DateTime FechaVenta { get; set; }
    public int IdCliente { get; set; }
    public Cliente? Cliente { get; set; }
    public ICollection<DetalleVentaDeServicio> Detalles { get; set; } = new List<DetalleVentaDeServicio>();
}
