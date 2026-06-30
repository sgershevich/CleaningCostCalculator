namespace CleaningCostCalculator.Models;

/// <summary>
/// Срочность выполнения заказа.
/// </summary>
public enum UrgencyType
{
    NotUrgent = 1,
    Tomorrow = 2,
    Today = 3,
    Custom = 99
}
