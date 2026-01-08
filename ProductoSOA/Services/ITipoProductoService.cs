using CoreWCF;
using ProductoSOA.Models;

namespace ProductoSOA.Services;

[ServiceContract]
public interface ITipoProductoService
{
    [OperationContract]
    Task<List<Tipo_Producto>> GetAllTipoProductos();

    [OperationContract]
    Task<Tipo_Producto?> GetTipoProductoById(int id);

    [OperationContract]
    Task<Tipo_Producto> CreateTipoProducto(Tipo_Producto tipoProducto);

    [OperationContract]
    Task<Tipo_Producto?> UpdateTipoProducto(int id, Tipo_Producto tipoProducto);

    [OperationContract]
    Task<bool> DeleteTipoProducto(int id);
}