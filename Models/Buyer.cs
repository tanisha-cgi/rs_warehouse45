namespace SanitaryWarehouseBillingApi.Models;

public partial class Buyer
{
    public int BuyerId { get; set; }

    public string BuyerName { get; set; } = null!;

    public string? MobileNo { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<BillMaster> BillMasters { get; set; } = new List<BillMaster>();

    public virtual ICollection<BuyerProductPrice> BuyerProductPrices { get; set; } = new List<BuyerProductPrice>();
}