namespace ComfortFurniture.Models;

internal sealed class ProductEditModel
{
    public int ProductId { get; set; }
    public string Article { get; set; } = string.Empty;
    public int ProductTypeId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal MinPartnerPrice { get; set; }
    public int MainMaterialTypeId { get; set; }
}
