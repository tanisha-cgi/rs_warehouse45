namespace SanitaryWarehouseBillingApi.DTOs;

public class ProductCreateUpdateDto
{
    public string ProductName { get; set; } = string.Empty;
    public decimal DefaultPrice { get; set; }
}