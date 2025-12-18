namespace ParcialProgramacion.Api.Models;

public class TipoDeCorte
{
    public int IdTipoDeCorte { get; set; }
    public string Nombre { get; set; } = default!;
    public decimal PrecioServicio { get; set; }
    public ICollection<DetalleVentaDeServicio> Detalles { get; set; } = new List<DetalleVentaDeServicio>();
}
