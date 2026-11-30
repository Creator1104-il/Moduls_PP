namespace ComfortFurniture.Models;

internal sealed class ProductListItem
{
    public int ProductId { get; set; }
    public string Article { get; set; } = string.Empty;
    public string ProductTypeName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal MinPartnerPrice { get; set; }
    public string MainMaterial { get; set; } = string.Empty;
    public int ProductionTimeHours { get; set; }
}
