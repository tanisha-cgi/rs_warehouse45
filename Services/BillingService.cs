using Microsoft.EntityFrameworkCore;
using SanitaryWarehouseBillingApi.Data;
using SanitaryWarehouseBillingApi.DTOs;
using SanitaryWarehouseBillingApi.Models;

namespace SanitaryWarehouseBillingApi.Services;

public class BillingService
{
    private readonly ApplicationDbContext _context;
    private const decimal GstPercent = 5m;

    public BillingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BillResponseDto> CreateBillAsync(CreateBillRequestDto dto)
    {
        var buyer = await _context.Buyers.FirstOrDefaultAsync(x => x.BuyerId == dto.BuyerId)
            ?? throw new Exception("Buyer not found");

        if (dto.Items == null || dto.Items.Count == 0)
        {
            throw new Exception("At least one item is required");
        }

        var billItems = new List<BillItemResponseDto>();
        var billDetails = new List<BillDetail>();
        decimal subTotal = 0;

        foreach (var item in dto.Items)
        {
            var product = await _context.Products.FirstOrDefaultAsync(x => x.ProductId == item.ProductId)
                ?? throw new Exception($"Product not found: {item.ProductId}");

            var customPrice = await _context.BuyerProductPrices
                .FirstOrDefaultAsync(x => x.BuyerId == dto.BuyerId && x.ProductId == item.ProductId);

            var rate = customPrice?.SellingPrice ?? product.DefaultPrice;
            var amount = item.Quantity * rate;

            subTotal += amount;

            billDetails.Add(new BillDetail
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Rate = rate,
                Amount = amount
            });

            billItems.Add(new BillItemResponseDto
            {
                ProductId = item.ProductId,
                ProductName = product.ProductName,
                Quantity = item.Quantity,
                Rate = rate,
                Amount = amount
            });
        }

        var gstAmount = Math.Round((subTotal * GstPercent) / 100, 2);
        var grandTotal = subTotal + gstAmount;

        var lastBillId = await _context.BillMasters
            .OrderByDescending(x => x.BillId)
            .Select(x => x.BillId)
            .FirstOrDefaultAsync();

        var nextBillNumber = lastBillId + 1;
        var billMaster = new BillMaster
        {
            BillNo = $"BILL-{nextBillNumber:000}",
            BuyerId = dto.BuyerId,
            BillDate = DateTime.Now,
            SubTotal = subTotal,
            GstAmount = gstAmount,
            GrandTotal = grandTotal
        };

        _context.BillMasters.Add(billMaster);
        await _context.SaveChangesAsync();

        foreach (var detail in billDetails)
        {
            detail.BillId = billMaster.BillId;
        }

        _context.BillDetails.AddRange(billDetails);
        await _context.SaveChangesAsync();

        return new BillResponseDto
        {
            BillId = billMaster.BillId,
            BillNo = billMaster.BillNo,
            BuyerName = buyer.BuyerName,
            BillDate = billMaster.BillDate,
            Items = billItems,
            SubTotal = billMaster.SubTotal,
            GstAmount = billMaster.GstAmount,
            GrandTotal = billMaster.GrandTotal
        };
    }

    public async Task<List<BillResponseDto>> GetAllBillsAsync()
    {
        var bills = await _context.BillMasters
            .Include(x => x.Buyer)
            .Include(x => x.BillDetails)
                .ThenInclude(x => x.Product)
            .OrderByDescending(x => x.BillDate)
            .ToListAsync();

        return bills.Select(MapBillResponse).ToList();
    }

    public async Task<BillResponseDto?> GetBillByIdAsync(int id)
    {
        var bill = await _context.BillMasters
            .Include(x => x.Buyer)
            .Include(x => x.BillDetails)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.BillId == id);

        if (bill == null)
        {
            return null;
        }

        return MapBillResponse(bill);
    }

    public async Task<bool> DeleteBillAsync(int id)
    {
        var bill = await _context.BillMasters
            .Include(x => x.BillDetails)
            .FirstOrDefaultAsync(x => x.BillId == id);

        if (bill == null)
        {
            return false;
        }

        _context.BillDetails.RemoveRange(bill.BillDetails);
        _context.BillMasters.Remove(bill);
        await _context.SaveChangesAsync();
        return true;
    }

    private static BillResponseDto MapBillResponse(BillMaster bill)
    {
        return new BillResponseDto
        {
            BillId = bill.BillId,
            BillNo = bill.BillNo,
            BuyerName = bill.Buyer.BuyerName,
            BillDate = bill.BillDate,
            Items = bill.BillDetails.Select(d => new BillItemResponseDto
            {
                ProductId = d.ProductId,
                ProductName = d.Product.ProductName,
                Quantity = d.Quantity,
                Rate = d.Rate,
                Amount = d.Amount
            }).ToList(),
            SubTotal = bill.SubTotal,
            GstAmount = bill.GstAmount,
            GrandTotal = bill.GrandTotal
        };
    }
}