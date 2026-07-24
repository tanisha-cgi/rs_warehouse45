using Microsoft.EntityFrameworkCore;
using SanitaryWarehouseBillingApi.Data;
using SanitaryWarehouseBillingApi.DTOs;

namespace SanitaryWarehouseBillingApi.Services;

public class DashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        return new DashboardDto
        {
            TotalBuyers = await _context.Buyers.CountAsync(),
            TotalProducts = await _context.Products.CountAsync(),
            TotalBills = await _context.BillMasters.CountAsync()
        };
    }
}