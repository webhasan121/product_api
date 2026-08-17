using ProductApi.Dtos;

namespace ProductApi.Services;

public interface IProductService
{
    Task<List<ProductResponseDto>> GetProductsAsync();

    Task<ProductResponseDto?> GetProductByIdAsync(int id);

    Task<ProductResponseDto> CreateProductAsync(ProductCreateDto dto);

    Task<ProductResponseDto?> UpdateProductAsync(
        int id,
        ProductUpdateDto dto);

    Task<bool> DeleteProductAsync(int id);
}