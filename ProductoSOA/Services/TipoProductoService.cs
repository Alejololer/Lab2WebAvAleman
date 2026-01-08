using Microsoft.EntityFrameworkCore;
using ProductoSOA.Data;
using ProductoSOA.Models;

namespace ProductoSOA.Services;

public class TipoProductoService : ITipoProductoService
{
    private readonly AppDbContext _context;

    public TipoProductoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Tipo_Producto>> GetAllTipoProductos()
    {
        return await _context.Tipo_Productos.ToListAsync();
    }

    public async Task<Tipo_Producto?> GetTipoProductoById(int id)
    {
        var tipoProducto = await _context.Tipo_Productos.FindAsync(id);
        return tipoProducto;
    }

    public async Task<Tipo_Producto> CreateTipoProducto(Tipo_Producto tipoProducto)
    {
        _context.Tipo_Productos.Add(tipoProducto);
        await _context.SaveChangesAsync();
        return tipoProducto;
    }

    public async Task<Tipo_Producto?> UpdateTipoProducto(int id, Tipo_Producto tipoProducto)
    {
        var existingTipoProducto = await _context.Tipo_Productos.FindAsync(id);
        if (existingTipoProducto == null)
        {
            return null;
        }

        existingTipoProducto.Tipo = tipoProducto.Tipo;
        await _context.SaveChangesAsync();
        return existingTipoProducto;
    }

    public async Task<bool> DeleteTipoProducto(int id)
    {
        var tipoProducto = await _context.Tipo_Productos.FindAsync(id);
        if (tipoProducto == null)
        {
            return false;
        }

        _context.Tipo_Productos.Remove(tipoProducto);
        await _context.SaveChangesAsync();
        return true;
    }
}