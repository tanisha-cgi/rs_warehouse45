namespace SanitaryWarehouseBillingApi.DTOs;

public class BuyerCreateUpdateDto
{
    public string BuyerName { get; set; } = string.Empty;
    public string? MobileNo { get; set; }
    public string? Address { get; set; }
}