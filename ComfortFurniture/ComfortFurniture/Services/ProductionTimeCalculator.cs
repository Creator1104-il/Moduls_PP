namespace ComfortFurniture.Services;

internal static class ProductionTimeCalculator
{
    public static int CalculateTotalHours(IEnumerable<decimal> workshopHours)
    {
        ArgumentNullException.ThrowIfNull(workshopHours);

        decimal totalHours = 0;

        foreach (decimal workshopHour in workshopHours)
        {
            if (workshopHour < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(workshopHours),
                    "Время изготовления в цехе не может быть отрицательным.");
            }

            totalHours += workshopHour;
        }

        // Округление вверх не позволяет потерять часть часа при суммировании.
        return checked((int)Math.Ceiling(totalHours));
    }
}
