namespace ComfortFurniture.Models;

internal sealed class ProductWorkshopListItem
{
    public string WorkshopName { get; set; } = string.Empty;
    public int WorkersCount { get; set; }
    public decimal ProductionTimeHours { get; set; }
}
