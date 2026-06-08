
using Catalog.Api.Models;

namespace Catalog.Api.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task DecreaseStockAsync(int productId, int quantity);
    }
}