namespace ProductoSOA.Models;

public class Tipo_Producto
{
    public int Id { get; set; }
	public string? Tipo { get; set; }

	// Navigation property
	public ICollection<Producto>? Productos { get; set; }
}