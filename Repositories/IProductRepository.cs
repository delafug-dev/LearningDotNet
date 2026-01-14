using System.Collections.Generic;
using System.Threading.Tasks;
using LearningDotNet.Entities;

namespace LearningDotNet.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<ProductEntity>> GetAllAsync();
        Task<ProductEntity> GetByIdAsync(int id);
        Task<ProductEntity> CreateAsync(ProductEntity product);
        Task<ProductEntity> UpdateAsync(ProductEntity product);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ProductEntity>> SearchProductsByNameAsync(string name);
        Task<IEnumerable<ProductEntity>> GetAvailableProductsAsync();
    }
}