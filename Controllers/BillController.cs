using Microsoft.AspNetCore.Mvc;
using SanitaryWarehouseBillingApi.DTOs;
using SanitaryWarehouseBillingApi.Helpers;
using SanitaryWarehouseBillingApi.Services;

namespace SanitaryWarehouseBillingApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BillController : ControllerBase
{
    private readonly BillingService _billingService;

    public BillController(BillingService billingService)
    {
        _billingService = billingService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBillRequestDto dto)
    {
        try
        {
            var data = await _billingService.CreateBillAsync(dto);
            return Ok(new ApiResponse<BillResponseDto>
            {
                Success = true,
                Message = "Operation completed successfully",
                Data = data
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new ApiResponse<string>
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var data = await _billingService.GetAllBillsAsync();
            return Ok(new ApiResponse<List<BillResponseDto>>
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
            var data = await _billingService.GetBillByIdAsync(id);
            if (data == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Bill not found"
                });
            }

            return Ok(new ApiResponse<BillResponseDto>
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
            var deleted = await _billingService.DeleteBillAsync(id);
            if (!deleted)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Bill not found"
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
}