using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearningDotNet.Entities;
using LearningDotNet.Models;
using LearningDotNet.Repositories;

namespace LearningDotNet.Services
{
    public class ProductService : IProductService
    {
        
        private readonly IProductRepository _repository;
        
        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        private Product MapToDto(ProductEntity entity)
        {
            return new Product
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Price = entity.Price,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,
                IsAvailable = entity.IsAvailable
            };
        }

        private ProductEntity MapToEntity(Product product)
        {
            return new ProductEntity
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                IsAvailable = product.IsAvailable
            };
        }
        
        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            var entities = await _repository.GetAllAsync();
            return entities.Select(MapToDto);
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return MapToDto(entity);
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            var entity = MapToEntity(product);
            var createdEntity = await _repository.CreateAsync(entity);
            return MapToDto(createdEntity);
        }

        public async Task<Product> UpdateProductAsync(int id, UpdateProductRequest request)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            // Solo actualiza las propiedades que vienen con valor
            if (request.Name != null) existing.Name = request.Name;
            if (request.Description != null) existing.Description = request.Description;
            if (request.Price.HasValue) existing.Price = request.Price.Value;
            if (request.IsAvailable.HasValue) existing.IsAvailable = request.IsAvailable.Value;

            existing.UpdatedAt = System.DateTime.UtcNow;

            var updatedEntity = await _repository.UpdateAsync(existing);
            return MapToDto(updatedEntity);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Product>> SearchProductsByNameAsync(string name)
        {
            var entities = await _repository.SearchProductsByNameAsync(name);
            return entities.Select(MapToDto);
        }

        public async Task<IEnumerable<Product>> GetAvailableProductsAsync()
        {
            var entities = await _repository.GetAvailableProductsAsync();
            return entities.Select(MapToDto);
        }
    }
}