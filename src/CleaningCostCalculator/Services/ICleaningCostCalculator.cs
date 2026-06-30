using CleaningCostCalculator.Models;

namespace CleaningCostCalculator.Services;

/// <summary>
/// Программный интерфейс расчета стоимости клининговых услуг.
/// </summary>
public interface ICleaningCostCalculator
{
    CalculationResult Calculate(CalculationRequest request, TariffConfiguration tariffConfiguration);
}
