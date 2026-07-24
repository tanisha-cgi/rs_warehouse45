namespace SanitaryWarehouseBillingApi.DTOs;

public class CreateBillRequestDto
{
    public int BuyerId { get; set; }
    public List<CreateBillItemDto> Items { get; set; } = new();
}

public class CreateBillItemDto
{
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
}

public class BillItemResponseDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal Amount { get; set; }
}

public class BillResponseDto
{
    public int BillId { get; set; }
    public string BillNo { get; set; } = string.Empty;
    public string BuyerName { get; set; } = string.Empty;
    public DateTime BillDate { get; set; }
    public List<BillItemResponseDto> Items { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal GstAmount { get; set; }
    public decimal GrandTotal { get; set; }
}