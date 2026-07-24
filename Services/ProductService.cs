using Microsoft.EntityFrameworkCore;
using SanitaryWarehouseBillingApi.Data;
using SanitaryWarehouseBillingApi.DTOs;
using SanitaryWarehouseBillingApi.Models;

namespace SanitaryWarehouseBillingApi.Services;

public class ProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.OrderBy(x => x.ProductName).ToListAsync();
    }

    public async Task<List<Product>> SearchAsync(string term)
    {
        term = term?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(term))
        {
            return await GetAllAsync();
        }

        return await _context.Products
            .Where(x => x.ProductName.Contains(term))
            .OrderBy(x => x.ProductName)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products.FirstOrDefaultAsync(x => x.ProductId == id);
    }

    public async Task<Product> AddAsync(ProductCreateUpdateDto dto)
    {
        var product = new Product
        {
            ProductName = dto.ProductName,
            DefaultPrice = dto.DefaultPrice
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product?> UpdateAsync(int id, ProductCreateUpdateDto dto)
    {
        var product = await _context.Products.FirstOrDefaultAsync(x => x.ProductId == id);
        if (product == null)
        {
            return null;
        }

        product.ProductName = dto.ProductName;
        product.DefaultPrice = dto.DefaultPrice;

        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(x => x.ProductId == id);
        if (product == null)
        {
            return false;
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }
}