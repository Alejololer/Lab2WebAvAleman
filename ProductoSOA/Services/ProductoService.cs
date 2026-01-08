using Microsoft.EntityFrameworkCore;
using ProductoSOA.Data;
using ProductoSOA.Models;

namespace ProductoSOA.Services;

public class ProductoService : IProductoService
{
    private readonly AppDbContext _context;

    public ProductoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Producto>> GetAllProductos()
    {
        return await _context.Productos.ToListAsync();
    }

    public async Task<Producto?> GetProductoById(int id)
    {
        var producto = await _context.Productos.FirstOrDefaultAsync(p => p.Id == id);
        return producto;
    }

    public async Task<Producto> CreateProducto(Producto producto)
    {
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return producto;
    }

    public async Task<Producto?> UpdateProducto(int id, Producto producto)
    {
        var existingProducto = await _context.Productos.FindAsync(id);
        if (existingProducto == null)
        {
            return null;
        }

        existingProducto.IdTipo = producto.IdTipo;
        existingProducto.Descripcion = producto.Descripcion;
        existingProducto.Valor = producto.Valor;
        existingProducto.Costo = producto.Costo;
        await _context.SaveChangesAsync();
        return existingProducto;
    }

    public async Task<bool> DeleteProducto(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto == null)
        {
            return false;
        }

        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();
        return true;
    }
}