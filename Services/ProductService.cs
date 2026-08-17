using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.Models;
using ProductApi.Dtos;


namespace ProductApi.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProductResponseDto>> GetProductsAsync()
    {
        var products = await _context.Products.ToListAsync();
        return products.Select(ToResponseDto).ToList();
    }


    public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return null;
        }

        return ToResponseDto(product);
    }

    public async Task<ProductResponseDto> CreateProductAsync(ProductCreateDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Description = dto.Description
        };

        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return ToResponseDto(product);
    }


    public async Task<ProductResponseDto?> UpdateProductAsync(int id, ProductUpdateDto dto)
    {
        var existingProduct = await _context.Products.FindAsync(id);

        if (existingProduct == null)
        {
            return null;
        }

        existingProduct.Name = dto.Name;
        existingProduct.Description = dto.Description;
        existingProduct.Price = dto.Price;

        await _context.SaveChangesAsync();

        return ToResponseDto(existingProduct);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var existingProduct = await _context.Products.FindAsync(id);

        if (existingProduct == null)
        {
            return false;
        }

        _context.Products.Remove(existingProduct);
        await _context.SaveChangesAsync();

        return true;
    }



    private static ProductResponseDto ToResponseDto(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Description = product.Description
        };
    }


}