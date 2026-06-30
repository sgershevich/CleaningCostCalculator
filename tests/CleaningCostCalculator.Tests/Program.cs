using CleaningCostCalculator.Models;
using CleaningCostCalculator.Services;

var calculator = new CleaningCostCalculator.Services.CleaningCostCalculator();
var tariff = TariffConfiguration.CreateDefault();
var passed = 0;
var failed = 0;

Run("Корректный расчет возвращает итоговую стоимость", () =>
{
    var result = calculator.Calculate(new CalculationRequest
    {
        ObjectType = CleaningObjectType.Apartment,
        Area = 50m,
        CleaningType = CleaningType.OneTime,
        Urgency = UrgencyType.NotUrgent
    }, tariff);

    AssertTrue(result.IsSuccess, "Расчет должен быть успешным.");
    AssertEqual(4500m, result.TotalPrice, "Итоговая стоимость должна быть 4500.");
});

Run("Некорректная площадь возвращает ошибку валидации", () =>
{
    var result = calculator.Calculate(new CalculationRequest
    {
        ObjectType = CleaningObjectType.Office,
        Area = 0m,
        CleaningType = CleaningType.OneTime,
        Urgency = UrgencyType.NotUrgent
    }, tariff);

    AssertTrue(!result.IsSuccess, "Расчет должен завершиться ошибкой.");
    AssertTrue(result.Errors.Any(error => error.Contains("Площадь")), "В ошибках должна быть площадь.");
});

Run("Минимальная стоимость заказа применяется", () =>
{
    var result = calculator.Calculate(new CalculationRequest
    {
        ObjectType = CleaningObjectType.Apartment,
        Area = 10m,
        CleaningType = CleaningType.Regular,
        Urgency = UrgencyType.NotUrgent
    }, tariff);

    AssertTrue(result.IsSuccess, "Расчет должен быть успешным.");
    AssertEqual(2500m, result.TotalPrice, "Должна примениться минимальная стоимость.");
});

Run("Дополнительные услуги добавляются к расчету", () =>
{
    var result = calculator.Calculate(new CalculationRequest
    {
        ObjectType = CleaningObjectType.Apartment,
        Area = 50m,
        CleaningType = CleaningType.OneTime,
        Urgency = UrgencyType.NotUrgent,
        AdditionalServices = new[]
        {
            new AdditionalService("Мытье окон", 1000m)
        }
    }, tariff);

    AssertTrue(result.IsSuccess, "Расчет должен быть успешным.");
    AssertEqual(5500m, result.TotalPrice, "Дополнительная услуга должна войти в стоимость.");
});

Console.WriteLine();
Console.WriteLine($"Проверки завершены. Успешно: {passed}. Ошибок: {failed}.");

if (failed > 0)
{
    Environment.ExitCode = 1;
}

void Run(string name, Action test)
{
    try
    {
        test();
        passed++;
        Console.WriteLine($"[OK] {name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"[FAIL] {name}: {ex.Message}");
    }
}

static void AssertTrue(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static void AssertEqual(decimal expected, decimal actual, string message)
{
    if (expected != actual)
    {
        throw new InvalidOperationException($"{message} Ожидалось: {expected}, получено: {actual}.");
    }
}
