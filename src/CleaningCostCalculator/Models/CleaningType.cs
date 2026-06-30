namespace CleaningCostCalculator.Models;

/// <summary>
/// Вид клининговой услуги.
/// </summary>
public enum CleaningType
{
    OneTime = 1,
    Regular = 2,
    AfterRepair = 3,
    AfterEmergency = 4,
    DryCleaning = 5,
    Disinfection = 6,
    WindowCleaning = 7,
    Industrial = 8,
    Other = 99
}
