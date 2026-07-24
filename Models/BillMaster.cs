namespace SanitaryWarehouseBillingApi.Models;

public partial class BillMaster
{
    public int BillId { get; set; }

    public string BillNo { get; set; } = null!;

    public int BuyerId { get; set; }

    public DateTime BillDate { get; set; }

    public decimal SubTotal { get; set; }

    public decimal GstAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public virtual ICollection<BillDetail> BillDetails { get; set; } = new List<BillDetail>();

    public virtual Buyer Buyer { get; set; } = null!;
}