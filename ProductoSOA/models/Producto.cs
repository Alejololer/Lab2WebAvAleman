using System.ComponentModel.DataAnnotations.Schema;

namespace ProductoSOA.Models;

public class Producto
{
	public int Id { get; set; }

	public int IdTipo { get; set; }

	public string? Descripcion { get; set; }
	public double Valor { get; set; }
	public double Costo { get; set; }

	// Navigation property
	[ForeignKey("IdTipo")]
	public Tipo_Producto? TipoProducto { get; set; }
}