namespace SanitaryWarehouseBillingApi.Models;

public partial class BillDetail
{
    public int DetailId { get; set; }

    public int BillId { get; set; }

    public int ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal Rate { get; set; }

    public decimal Amount { get; set; }

    public virtual BillMaster Bill { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}