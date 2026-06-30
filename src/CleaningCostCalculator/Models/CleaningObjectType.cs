namespace CleaningCostCalculator.Models;

/// <summary>
/// Тип объекта, для которого выполняется уборка.
/// </summary>
public enum CleaningObjectType
{
    Apartment = 1,
    Cottage = 2,
    Office = 3,
    Shop = 4,
    Mall = 5,
    Warehouse = 6,
    Production = 7,
    Other = 99
}
