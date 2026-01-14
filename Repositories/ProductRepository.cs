﻿using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LearningDotNet.Data;
using LearningDotNet.Entities;
using Microsoft.EntityFrameworkCore;

namespace LearningDotNet.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        
        public  ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductEntity> CreateAsync(ProductEntity product)
        {
            await  _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<ProductEntity> UpdateAsync(ProductEntity product)
        {
            var existing = await _context.Products.FindAsync(product.Id);
            if (existing == null)
            {
                return null;
            }

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.IsAvailable = product.IsAvailable;
            existing.UpdatedAt = System.DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }
        
        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductEntity>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }
        
        public async Task<ProductEntity> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task<bool> IsProductExistAsync(int id)
        {
            return await _context.Products.AnyAsync(p => p.Id == id);
        }
        
        public async Task<IEnumerable<ProductEntity>> SearchProductsByNameAsync(string name)
        {
            return await _context.Products
                .Where(p => p.Name.Contains(name))
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductEntity>> GetAvailableProductsAsync()
        {
            return await _context.Products
                .Where(p => p.IsAvailable)
                .ToListAsync();
        }
    }
}