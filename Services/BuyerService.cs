using Microsoft.EntityFrameworkCore;
using SanitaryWarehouseBillingApi.Data;
using SanitaryWarehouseBillingApi.DTOs;
using SanitaryWarehouseBillingApi.Models;

namespace SanitaryWarehouseBillingApi.Services;

public class BuyerService
{
    private readonly ApplicationDbContext _context;

    public BuyerService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Buyer>> GetAllAsync()
    {
        return await _context.Buyers.OrderBy(x => x.BuyerName).ToListAsync();
    }

    public async Task<List<Buyer>> SearchAsync(string term)
    {
        term = term?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(term))
        {
            return await GetAllAsync();
        }

        return await _context.Buyers
            .Where(x => x.BuyerName.Contains(term) || (x.MobileNo != null && x.MobileNo.Contains(term)))
            .OrderBy(x => x.BuyerName)
            .ToListAsync();
    }

    public async Task<Buyer?> GetByIdAsync(int id)
    {
        return await _context.Buyers.FirstOrDefaultAsync(x => x.BuyerId == id);
    }

    public async Task<Buyer> AddAsync(BuyerCreateUpdateDto dto)
    {
        var buyer = new Buyer
        {
            BuyerName = dto.BuyerName,
            MobileNo = dto.MobileNo,
            Address = dto.Address
        };

        _context.Buyers.Add(buyer);
        await _context.SaveChangesAsync();
        return buyer;
    }

    public async Task<Buyer?> UpdateAsync(int id, BuyerCreateUpdateDto dto)
    {
        var buyer = await _context.Buyers.FirstOrDefaultAsync(x => x.BuyerId == id);
        if (buyer == null)
        {
            return null;
        }

        buyer.BuyerName = dto.BuyerName;
        buyer.MobileNo = dto.MobileNo;
        buyer.Address = dto.Address;

        await _context.SaveChangesAsync();
        return buyer;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var buyer = await _context.Buyers.FirstOrDefaultAsync(x => x.BuyerId == id);
        if (buyer == null)
        {
            return false;
        }

        _context.Buyers.Remove(buyer);
        await _context.SaveChangesAsync();
        return true;
    }
}