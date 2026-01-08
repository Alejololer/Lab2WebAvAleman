using System.ServiceModel;
using CoreWCF;
using ProductoSOA.Models;

namespace ProductoSOA.Services;

[ServiceContract]
public interface IProductoService
{
    [OperationContract]
    Task<List<Producto>> GetAllProductos();

    [OperationContract]
    Task<Producto?> GetProductoById(int id);

    [OperationContract]
    Task<Producto> CreateProducto(Producto producto);

    [OperationContract]
    Task<Producto?> UpdateProducto(int id, Producto producto);

    [OperationContract]
    Task<bool> DeleteProducto(int id);
}