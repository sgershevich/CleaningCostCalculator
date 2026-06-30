namespace CleaningCostCalculator.Models;

/// <summary>
/// Строка расшифровки расчета стоимости.
/// </summary>
public sealed record CostBreakdownItem(string Name, decimal Value, string Description);
