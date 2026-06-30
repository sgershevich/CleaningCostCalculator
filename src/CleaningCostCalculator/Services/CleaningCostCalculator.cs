using CleaningCostCalculator.Models;

namespace CleaningCostCalculator.Services;

/// <summary>
/// Сервис предварительного расчета стоимости клининговых услуг.
/// </summary>
public sealed class CleaningCostCalculator : ICleaningCostCalculator
{
    public CalculationResult Calculate(CalculationRequest request, TariffConfiguration tariffConfiguration)
    {
        var errors = Validate(request, tariffConfiguration);
        if (errors.Count > 0)
        {
            return CalculationResult.Failure(errors);
        }

        var objectCoefficient = tariffConfiguration.ObjectTypeCoefficients[request.ObjectType];
        var cleaningCoefficient = tariffConfiguration.CleaningTypeCoefficients[request.CleaningType];
        var urgencyCoefficient = request.Urgency == UrgencyType.Custom
            ? request.CustomUrgencyCoefficient!.Value
            : tariffConfiguration.UrgencyCoefficients[request.Urgency];

        var basePrice = request.Area * tariffConfiguration.PricePerSquareMeter;
        var calculatedPrice = basePrice * objectCoefficient * cleaningCoefficient * urgencyCoefficient;
        var additionalServicesPrice = request.AdditionalServices.Sum(service => service.Price);
        var priceBeforeMinimum = calculatedPrice + additionalServicesPrice;
        var totalPrice = Math.Round(
            Math.Max(priceBeforeMinimum, tariffConfiguration.MinimumOrderPrice),
            0,
            MidpointRounding.AwayFromZero);

        var breakdown = new List<CostBreakdownItem>
        {
            new("Площадь помещения", request.Area, "Количество квадратных метров"),
            new("Ставка за м2", tariffConfiguration.PricePerSquareMeter, "Базовая ставка"),
            new("Базовая стоимость", basePrice, "Площадь x ставка"),
            new($"Тип объекта: {GetObjectTypeName(request.ObjectType)}", objectCoefficient, "Коэффициент"),
            new($"Тип уборки: {GetCleaningTypeName(request.CleaningType)}", cleaningCoefficient, "Коэффициент"),
            new($"Срочность: {GetUrgencyName(request.Urgency)}", urgencyCoefficient, "Коэффициент"),
            new("Дополнительные услуги", additionalServicesPrice, "Сумма выбранных услуг"),
            new("Итоговая стоимость", totalPrice, "Округленная стоимость заказа")
        };

        foreach (var service in request.AdditionalServices)
        {
            breakdown.Add(new CostBreakdownItem(service.Name, service.Price, "Дополнительная услуга"));
        }

        return CalculationResult.Success(totalPrice, breakdown);
    }

    private static List<string> Validate(CalculationRequest request, TariffConfiguration tariffConfiguration)
    {
        var errors = new List<string>();

        if (request.Area <= 0)
        {
            errors.Add("Площадь помещения должна быть положительным числом.");
        }

        if (tariffConfiguration.PricePerSquareMeter <= 0)
        {
            errors.Add("Базовая ставка за квадратный метр должна быть больше нуля.");
        }

        if (tariffConfiguration.MinimumOrderPrice < 0)
        {
            errors.Add("Минимальная стоимость заказа не может быть отрицательной.");
        }

        if (!tariffConfiguration.ObjectTypeCoefficients.ContainsKey(request.ObjectType))
        {
            errors.Add("Для выбранного типа объекта не задан коэффициент.");
        }

        if (!tariffConfiguration.CleaningTypeCoefficients.ContainsKey(request.CleaningType))
        {
            errors.Add("Для выбранного типа уборки не задан коэффициент.");
        }

        if (request.Urgency == UrgencyType.Custom)
        {
            if (request.CustomUrgencyCoefficient is null or <= 0)
            {
                errors.Add("Пользовательский коэффициент срочности должен быть больше нуля.");
            }
        }
        else if (!tariffConfiguration.UrgencyCoefficients.ContainsKey(request.Urgency))
        {
            errors.Add("Для выбранной срочности не задан коэффициент.");
        }

        foreach (var service in request.AdditionalServices)
        {
            if (string.IsNullOrWhiteSpace(service.Name))
            {
                errors.Add("Название дополнительной услуги не должно быть пустым.");
            }

            if (service.Price < 0)
            {
                errors.Add($"Стоимость услуги '{service.Name}' не может быть отрицательной.");
            }
        }

        return errors;
    }

    private static string GetObjectTypeName(CleaningObjectType objectType)
    {
        return objectType switch
        {
            CleaningObjectType.Apartment => "Квартира",
            CleaningObjectType.Cottage => "Коттедж",
            CleaningObjectType.Office => "Офис",
            CleaningObjectType.Shop => "Магазин",
            CleaningObjectType.Mall => "Торговый центр",
            CleaningObjectType.Warehouse => "Склад",
            CleaningObjectType.Production => "Производственное помещение",
            _ => "Другое"
        };
    }

    private static string GetCleaningTypeName(CleaningType cleaningType)
    {
        return cleaningType switch
        {
            CleaningType.OneTime => "Разовая уборка",
            CleaningType.Regular => "Регулярная уборка",
            CleaningType.AfterRepair => "После ремонта",
            CleaningType.AfterEmergency => "После происшествия",
            CleaningType.DryCleaning => "Химчистка",
            CleaningType.Disinfection => "Дезинфекция",
            CleaningType.WindowCleaning => "Мытье окон",
            CleaningType.Industrial => "Промышленный клининг",
            _ => "Другое"
        };
    }

    private static string GetUrgencyName(UrgencyType urgency)
    {
        return urgency switch
        {
            UrgencyType.NotUrgent => "Не срочно",
            UrgencyType.Tomorrow => "Завтра",
            UrgencyType.Today => "Сегодня",
            _ => "Пользовательская"
        };
    }
}
