using Microsoft.AspNetCore.Mvc;
using SanitaryWarehouseBillingApi.DTOs;
using SanitaryWarehouseBillingApi.Helpers;
using SanitaryWarehouseBillingApi.Models;
using SanitaryWarehouseBillingApi.Services;

namespace SanitaryWarehouseBillingApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var data = await _productService.GetAllAsync();
            return Ok(new ApiResponse<List<Product>>
            {
                Success = true,
                Message = "Operation completed successfully",
                Data = data
            });
        }
        catch
        {
            return StatusCode(500, new ApiResponse<string>
            {
                Success = false,
                Message = "Something went wrong"
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var data = await _productService.GetByIdAsync(id);
            if (data == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Product not found"
                });
            }

            return Ok(new ApiResponse<Product>
            {
                Success = true,
                Message = "Operation completed successfully",
                Data = data
            });
        }
        catch
        {
            return StatusCode(500, new ApiResponse<string>
            {
                Success = false,
                Message = "Something went wrong"
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductCreateUpdateDto dto)
    {
        try
        {
            var data = await _productService.AddAsync(dto);
            return Ok(new ApiResponse<Product>
            {
                Success = true,
                Message = "Operation completed successfully",
                Data = data
            });
        }
        catch
        {
            return StatusCode(500, new ApiResponse<string>
            {
                Success = false,
                Message = "Something went wrong"
            });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductCreateUpdateDto dto)
    {
        try
        {
            var data = await _productService.UpdateAsync(id, dto);
            if (data == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Product not found"
                });
            }

            return Ok(new ApiResponse<Product>
            {
                Success = true,
                Message = "Operation completed successfully",
                Data = data
            });
        }
        catch
        {
            return StatusCode(500, new ApiResponse<string>
            {
                Success = false,
                Message = "Something went wrong"
            });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _productService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Product not found"
                });
            }

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Operation completed successfully"
            });
        }
        catch
        {
            return StatusCode(500, new ApiResponse<string>
            {
                Success = false,
                Message = "Something went wrong"
            });
        }
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term)
    {
        try
        {
            var data = await _productService.SearchAsync(term);
            return Ok(new ApiResponse<List<Product>>
            {
                Success = true,
                Message = "Operation completed successfully",
                Data = data
            });
        }
        catch
        {
            return StatusCode(500, new ApiResponse<string>
            {
                Success = false,
                Message = "Something went wrong"
            });
        }
    }
}