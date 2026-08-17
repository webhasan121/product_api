using Microsoft.AspNetCore.Mvc;
using ProductApi.Services;
using ProductApi.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace ProductApi.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _productService.GetProductsAsync();

        return Ok(products);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateProduct(ProductCreateDto dto)
    {
        var product = await _productService.CreateProductAsync(dto);

        return Ok(product);
    }



    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        if (product == null)
        {
            return NotFound(
                new { message = "Product not found" }
            );
        }

        return Ok(product);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, ProductUpdateDto dto)
    {
        var updatedProduct = await _productService.UpdateProductAsync(id, dto);

        if (updatedProduct == null)
        {
            return NotFound(
                new { message = "Product not found" }
            );
        }

        return Ok(updatedProduct);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var isDeleted = await _productService.DeleteProductAsync(id);

        if (!isDeleted)
        {
            return NotFound(
                new { message = "Product not found" }
            );
        }

        return Ok(
            new { message = "Product deleted successfully" }
        );
    }



}