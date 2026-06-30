namespace CleaningCostCalculator.Models;

/// <summary>
/// Тарифная конфигурация для расчета стоимости уборки.
/// </summary>
public sealed class TariffConfiguration
{
    public decimal PricePerSquareMeter { get; init; } = 90m;

    public decimal MinimumOrderPrice { get; init; } = 2500m;

    public Dictionary<CleaningObjectType, decimal> ObjectTypeCoefficients { get; init; } = new();

    public Dictionary<CleaningType, decimal> CleaningTypeCoefficients { get; init; } = new();

    public Dictionary<UrgencyType, decimal> UrgencyCoefficients { get; init; } = new();

    public static TariffConfiguration CreateDefault()
    {
        return new TariffConfiguration
        {
            PricePerSquareMeter = 90m,
            MinimumOrderPrice = 2500m,
            ObjectTypeCoefficients = new Dictionary<CleaningObjectType, decimal>
            {
                [CleaningObjectType.Apartment] = 1.00m,
                [CleaningObjectType.Cottage] = 1.25m,
                [CleaningObjectType.Office] = 1.10m,
                [CleaningObjectType.Shop] = 1.15m,
                [CleaningObjectType.Mall] = 1.30m,
                [CleaningObjectType.Warehouse] = 1.20m,
                [CleaningObjectType.Production] = 1.45m,
                [CleaningObjectType.Other] = 1.00m
            },
            CleaningTypeCoefficients = new Dictionary<CleaningType, decimal>
            {
                [CleaningType.OneTime] = 1.00m,
                [CleaningType.Regular] = 0.85m,
                [CleaningType.AfterRepair] = 1.60m,
                [CleaningType.AfterEmergency] = 1.90m,
                [CleaningType.DryCleaning] = 1.40m,
                [CleaningType.Disinfection] = 1.30m,
                [CleaningType.WindowCleaning] = 1.20m,
                [CleaningType.Industrial] = 1.70m,
                [CleaningType.Other] = 1.00m
            },
            UrgencyCoefficients = new Dictionary<UrgencyType, decimal>
            {
                [UrgencyType.NotUrgent] = 1.00m,
                [UrgencyType.Tomorrow] = 1.10m,
                [UrgencyType.Today] = 1.25m,
                [UrgencyType.Custom] = 1.00m
            }
        };
    }
}
