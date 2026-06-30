namespace CleaningCostCalculator.Models;

/// <summary>
/// Результат расчета стоимости уборки.
/// </summary>
public sealed class CalculationResult
{
    private CalculationResult(
        bool isSuccess,
        decimal totalPrice,
        IReadOnlyList<CostBreakdownItem> breakdown,
        IReadOnlyList<string> errors)
    {
        IsSuccess = isSuccess;
        TotalPrice = totalPrice;
        Breakdown = breakdown;
        Errors = errors;
    }

    public bool IsSuccess { get; }

    public decimal TotalPrice { get; }

    public IReadOnlyList<CostBreakdownItem> Breakdown { get; }

    public IReadOnlyList<string> Errors { get; }

    public static CalculationResult Success(decimal totalPrice, IReadOnlyList<CostBreakdownItem> breakdown)
    {
        return new CalculationResult(true, totalPrice, breakdown, Array.Empty<string>());
    }

    public static CalculationResult Failure(IReadOnlyList<string> errors)
    {
        return new CalculationResult(false, 0m, Array.Empty<CostBreakdownItem>(), errors);
    }
}
