namespace CleaningCostCalculator.Models;

/// <summary>
/// Дополнительная услуга, включаемая в расчет стоимости.
/// </summary>
public sealed record AdditionalService(string Name, decimal Price);
