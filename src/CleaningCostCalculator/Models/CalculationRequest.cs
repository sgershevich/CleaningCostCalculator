namespace CleaningCostCalculator.Models;

/// <summary>
/// Входные параметры для предварительного расчета стоимости уборки.
/// </summary>
public sealed class CalculationRequest
{
    public CleaningObjectType ObjectType { get; init; }

    public decimal Area { get; init; }

    public CleaningType CleaningType { get; init; }

    public UrgencyType Urgency { get; init; }

    public decimal? CustomUrgencyCoefficient { get; init; }

    public IReadOnlyCollection<AdditionalService> AdditionalServices { get; init; }
        = Array.Empty<AdditionalService>();
}
