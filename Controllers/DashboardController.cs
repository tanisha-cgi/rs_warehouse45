using Microsoft.AspNetCore.Mvc;
using SanitaryWarehouseBillingApi.DTOs;
using SanitaryWarehouseBillingApi.Helpers;
using SanitaryWarehouseBillingApi.Services;

namespace SanitaryWarehouseBillingApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _dashboardService;

    public DashboardController(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        try
        {
            var data = await _dashboardService.GetDashboardAsync();
            return Ok(new ApiResponse<DashboardDto>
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