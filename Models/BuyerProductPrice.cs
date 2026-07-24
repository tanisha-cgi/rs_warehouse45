namespace SanitaryWarehouseBillingApi.Models;

public partial class BuyerProductPrice
{
    public int Id { get; set; }

    public int BuyerId { get; set; }

    public int ProductId { get; set; }

    public decimal SellingPrice { get; set; }

    public virtual Buyer Buyer { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}