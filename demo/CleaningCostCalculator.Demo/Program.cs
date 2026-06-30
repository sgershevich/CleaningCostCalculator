using System.Globalization;
using System.Net;
using CleaningCostCalculator.Models;
using CleaningCostCalculator.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ICleaningCostCalculator, CleaningCostCalculator.Services.CleaningCostCalculator>();
builder.Services.AddSingleton(TariffConfiguration.CreateDefault());

var app = builder.Build();

app.MapGet("/", () => Results.Content(RenderPage(), "text/html; charset=utf-8"));

app.MapPost("/calculate", async (
    HttpRequest httpRequest,
    ICleaningCostCalculator calculator,
    TariffConfiguration tariffConfiguration) =>
{
    var form = await httpRequest.ReadFormAsync();
    var request = BuildCalculationRequest(form);
    var result = calculator.Calculate(request, tariffConfiguration);

    return Results.Content(RenderPage(request, result), "text/html; charset=utf-8");
});

app.Run();

static CalculationRequest BuildCalculationRequest(IFormCollection form)
{
    var services = new List<AdditionalService>();

    if (form.ContainsKey("windows"))
    {
        services.Add(new AdditionalService("Мытье окон", 1200m));
    }

    if (form.ContainsKey("furniture"))
    {
        services.Add(new AdditionalService("Чистка мебели", 1800m));
    }

    if (form.ContainsKey("kitchen"))
    {
        services.Add(new AdditionalService("Глубокая уборка кухни", 1500m));
    }

    return new CalculationRequest
    {
        ObjectType = ParseEnum(form["objectType"], CleaningObjectType.Apartment),
        Area = ParseDecimal(form["area"], 0m),
        CleaningType = ParseEnum(form["cleaningType"], CleaningType.OneTime),
        Urgency = ParseEnum(form["urgency"], UrgencyType.NotUrgent),
        AdditionalServices = services
    };
}

static TEnum ParseEnum<TEnum>(string? value, TEnum fallback)
    where TEnum : struct
{
    return Enum.TryParse<TEnum>(value, out var parsed) ? parsed : fallback;
}

static decimal ParseDecimal(string? value, decimal fallback)
{
    if (string.IsNullOrWhiteSpace(value))
    {
        return fallback;
    }

    value = value.Replace(',', '.');
    return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var result)
        ? result
        : fallback;
}

static string RenderPage(CalculationRequest? request = null, CalculationResult? result = null)
{
    var resultHtml = result is null
        ? RenderEmptyResult()
        : RenderResult(result);

    return $$"""
<!doctype html>
<html lang="ru">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>CleanSpace - клининг с расчетом стоимости</title>
    <style>
        :root {
            font-family: Inter, Arial, sans-serif;
            color: #17211b;
            background: #f4f7f4;
            --green: #297a4a;
            --green-dark: #15562f;
            --mint: #e8f5ed;
            --card: #ffffff;
            --border: #dce7df;
            --muted: #65736b;
            --shadow: 0 18px 50px rgba(28, 85, 50, 0.12);
        }

        * {
            box-sizing: border-box;
        }

        html {
            scroll-behavior: smooth;
        }

        body {
            margin: 0;
            background:
                radial-gradient(circle at 20% 0%, rgba(87, 181, 124, 0.22), transparent 30%),
                linear-gradient(180deg, #f7fbf8 0%, #eef6f1 100%);
        }

        a {
            color: inherit;
            text-decoration: none;
        }

        .site-header {
            position: sticky;
            top: 0;
            z-index: 5;
            background: rgba(255, 255, 255, 0.86);
            backdrop-filter: blur(14px);
            border-bottom: 1px solid var(--border);
        }

        .nav,
        .section {
            width: min(1160px, calc(100% - 40px));
            margin: 0 auto;
        }

        .nav {
            display: flex;
            align-items: center;
            justify-content: space-between;
            min-height: 74px;
            gap: 20px;
        }

        .logo {
            display: inline-flex;
            align-items: center;
            gap: 10px;
            font-weight: 900;
            font-size: 20px;
        }

        .logo-mark {
            width: 38px;
            height: 38px;
            display: grid;
            place-items: center;
            border-radius: 14px;
            color: white;
            background: linear-gradient(135deg, var(--green), #65b782);
        }

        .nav-links {
            display: flex;
            align-items: center;
            gap: 22px;
            color: var(--muted);
            font-size: 15px;
        }

        .nav-cta,
        .button {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            border: 0;
            border-radius: 999px;
            padding: 13px 20px;
            color: white;
            background: var(--green);
            font-weight: 800;
            cursor: pointer;
        }

        .nav-cta:hover,
        .button:hover {
            background: var(--green-dark);
        }

        .section {
            padding: 76px 0;
        }

        .hero {
            display: grid;
            grid-template-columns: 1.05fr 0.95fr;
            gap: 36px;
            align-items: center;
            min-height: 620px;
        }

        .eyebrow {
            margin: 0 0 12px;
            color: var(--green);
            font-size: 12px;
            font-weight: 900;
            letter-spacing: 0.12em;
            text-transform: uppercase;
        }

        h1,
        h2,
        h3,
        p {
            margin-top: 0;
        }

        h1 {
            margin-bottom: 20px;
            font-size: clamp(42px, 6vw, 72px);
            line-height: 0.98;
            letter-spacing: -0.06em;
        }

        h2 {
            margin-bottom: 14px;
            font-size: clamp(30px, 4vw, 48px);
            line-height: 1.05;
            letter-spacing: -0.04em;
        }

        h3 {
            margin-bottom: 10px;
            font-size: 22px;
        }

        .lead {
            color: var(--muted);
            font-size: 19px;
            line-height: 1.65;
        }

        .hero-actions {
            display: flex;
            flex-wrap: wrap;
            gap: 14px;
            margin-top: 30px;
        }

        .button.secondary {
            color: var(--green-dark);
            background: white;
            border: 1px solid var(--border);
        }

        .hero-card,
        .card,
        .calculator-card,
        .result-card,
        .contact-card {
            background: rgba(255, 255, 255, 0.94);
            border: 1px solid var(--border);
            border-radius: 28px;
            box-shadow: var(--shadow);
        }

        .hero-card {
            padding: 28px;
        }

        .hero-image {
            display: grid;
            place-items: center;
            min-height: 420px;
            border-radius: 24px;
            background:
                linear-gradient(135deg, rgba(41, 122, 74, 0.9), rgba(101, 183, 130, 0.9)),
                repeating-linear-gradient(45deg, transparent 0 14px, rgba(255, 255, 255, 0.14) 14px 16px);
            color: white;
            text-align: center;
            padding: 30px;
        }

        .hero-image strong {
            display: block;
            margin-bottom: 12px;
            font-size: 34px;
            line-height: 1.1;
        }

        .stats {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 14px;
            margin-top: 18px;
        }

        .stat {
            padding: 18px;
            border-radius: 20px;
            background: var(--mint);
        }

        .stat strong {
            display: block;
            font-size: 26px;
            color: var(--green-dark);
        }

        .section-head {
            max-width: 700px;
            margin-bottom: 28px;
        }

        .cards {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 18px;
        }

        .card {
            padding: 26px;
        }

        .card p,
        .contact-card p {
            color: var(--muted);
            line-height: 1.6;
        }

        .icon {
            width: 46px;
            height: 46px;
            display: grid;
            place-items: center;
            margin-bottom: 18px;
            border-radius: 16px;
            background: var(--mint);
            color: var(--green-dark);
            font-weight: 900;
        }

        .steps {
            counter-reset: step;
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 16px;
        }

        .step {
            position: relative;
            padding: 26px;
            border-radius: 24px;
            background: white;
            border: 1px solid var(--border);
        }

        .step::before {
            counter-increment: step;
            content: counter(step);
            display: grid;
            place-items: center;
            width: 38px;
            height: 38px;
            margin-bottom: 18px;
            border-radius: 50%;
            color: white;
            background: var(--green);
            font-weight: 900;
        }

        .calculator-section {
            display: grid;
            grid-template-columns: minmax(0, 1.1fr) minmax(340px, 0.9fr);
            gap: 22px;
            align-items: start;
        }

        .calculator-card,
        .result-card,
        .contact-card {
            padding: 28px;
        }

        .form-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 16px;
        }

        label {
            display: block;
            margin-bottom: 8px;
            font-weight: 800;
        }

        input,
        select {
            width: 100%;
            border: 1px solid var(--border);
            border-radius: 16px;
            padding: 14px;
            background: white;
            color: #17211b;
            font: inherit;
        }

        .checks {
            display: grid;
            gap: 10px;
            margin-top: 16px;
        }

        .check {
            display: flex;
            align-items: center;
            gap: 10px;
            padding: 13px 14px;
            border: 1px solid var(--border);
            border-radius: 16px;
            background: #fbfdfc;
        }

        .check input {
            width: auto;
        }

        .result-card {
            position: sticky;
            top: 96px;
        }

        .price {
            margin: 8px 0 18px;
            color: var(--green-dark);
            font-size: 42px;
            font-weight: 950;
            letter-spacing: -0.04em;
        }

        .breakdown {
            display: grid;
            gap: 10px;
        }

        .row {
            display: flex;
            justify-content: space-between;
            gap: 18px;
            padding-bottom: 10px;
            border-bottom: 1px solid var(--border);
        }

        .row span:first-child {
            color: var(--muted);
        }

        .row span:last-child {
            font-weight: 900;
            white-space: nowrap;
        }

        .errors {
            margin: 0;
            padding-left: 20px;
            color: #a83232;
        }

        .contact-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 18px;
        }

        .footer {
            background: #102118;
            color: rgba(255, 255, 255, 0.78);
            margin-top: 20px;
            padding: 44px 0 26px;
        }

        .footer-inner {
            width: min(1160px, calc(100% - 40px));
            margin: 0 auto;
            display: grid;
            grid-template-columns: 1.2fr 0.8fr 0.8fr;
            gap: 28px;
        }

        .footer strong {
            display: block;
            margin-bottom: 12px;
            color: white;
            font-size: 18px;
        }

        .footer a,
        .footer span {
            display: block;
            margin-bottom: 8px;
            color: rgba(255, 255, 255, 0.72);
        }

        .footer-bottom {
            width: min(1160px, calc(100% - 40px));
            margin: 28px auto 0;
            padding-top: 18px;
            border-top: 1px solid rgba(255, 255, 255, 0.12);
            color: rgba(255, 255, 255, 0.55);
            font-size: 14px;
        }

        @media (max-width: 940px) {
            .hero,
            .calculator-section,
            .contact-grid,
            .footer-inner {
                grid-template-columns: 1fr;
            }

            .cards,
            .steps {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }

            .result-card {
                position: static;
            }
        }

        @media (max-width: 640px) {
            .nav-links {
                display: none;
            }

            .cards,
            .steps,
            .form-grid,
            .stats {
                grid-template-columns: 1fr;
            }
        }
    </style>
</head>
<body>
    <header class="site-header">
        <nav class="nav">
            <a class="logo" href="#">
                <span class="logo-mark">CS</span>
                <span>CleanSpace</span>
            </a>
            <div class="nav-links">
                <a href="#services">Услуги</a>
                <a href="#process">Как работаем</a>
                <a href="#calculator">Калькулятор</a>
                <a href="#contacts">Контакты</a>
            </div>
            <a class="nav-cta" href="#calculator">Рассчитать</a>
        </nav>
    </header>

    <main>
        <section class="section hero">
            <div>
                <p class="eyebrow">Клининг для квартир, офисов и коммерческих помещений</p>
                <h1>Чистота без сюрпризов по цене</h1>
                <p class="lead">Профессиональная уборка квартир, офисов и коммерческих помещений с понятной предварительной стоимостью прямо на сайте.</p>
                <div class="hero-actions">
                    <a class="button" href="#calculator">Рассчитать стоимость</a>
                    <a class="button secondary" href="#services">Посмотреть услуги</a>
                </div>
            </div>
            <div class="hero-card">
                <div class="hero-image">
                    <div>
                        <strong>Уборка под ключ</strong>
                        <p>Квартира, офис, склад или помещение после ремонта. Стоимость считается автоматически.</p>
                    </div>
                </div>
                <div class="stats">
                    <div class="stat"><strong>24/7</strong><span>заявки</span></div>
                    <div class="stat"><strong>15 мин</strong><span>на расчет</span></div>
                    <div class="stat"><strong>от 2500</strong><span>минимальный заказ</span></div>
                </div>
            </div>
        </section>

        <section class="section" id="services">
            <div class="section-head">
                <p class="eyebrow">Услуги</p>
                <h2>Основные услуги</h2>
                <p class="lead">Подбираем формат уборки под помещение, сроки и уровень загрязнения.</p>
            </div>
            <div class="cards">
                <article class="card">
                    <div class="icon">01</div>
                    <h3>Уборка квартир</h3>
                    <p>Разовая и регулярная уборка жилых помещений с учетом площади и дополнительных услуг.</p>
                </article>
                <article class="card">
                    <div class="icon">02</div>
                    <h3>Офисный клининг</h3>
                    <p>Поддерживающая уборка офисов, торговых помещений и рабочих зон.</p>
                </article>
                <article class="card">
                    <div class="icon">03</div>
                    <h3>После ремонта</h3>
                    <p>Повышенный коэффициент сложности для помещений после ремонта и строительной пыли.</p>
                </article>
            </div>
        </section>

        <section class="section" id="advantages">
            <div class="section-head">
                <p class="eyebrow">Преимущества</p>
                <h2>Почему такой расчет удобнее</h2>
            </div>
            <div class="cards">
                <article class="card">
                    <div class="icon">✓</div>
                    <h3>Цена видна сразу</h3>
                    <p>Пользователь получает сумму на странице, а не просто отправляет заявку в пустоту.</p>
                </article>
                <article class="card">
                    <div class="icon">API</div>
                    <h3>Логика отдельно</h3>
                    <p>Стоимость формируется по площади, типу помещения, виду уборки и выбранным дополнительным услугам.</p>
                </article>
                <article class="card">
                    <div class="icon">↻</div>
                    <h3>Можно переиспользовать</h3>
                    <p>Можно быстро подобрать подходящий вариант уборки и сразу перейти к оформлению заявки.</p>
                </article>
            </div>
        </section>

        <section class="section" id="process">
            <div class="section-head">
                <p class="eyebrow">Этапы</p>
                <h2>Как работает заявка</h2>
            </div>
            <div class="steps">
                <div class="step"><h3>Выбор объекта</h3><p>Пользователь выбирает квартиру, офис, склад или другой тип помещения.</p></div>
                <div class="step"><h3>Параметры</h3><p>Указывается площадь, вид уборки, срочность и дополнительные услуги.</p></div>
                <div class="step"><h3>Расчет</h3><p>Система показывает предварительную стоимость уборки с учетом выбранных параметров.</p></div>
                <div class="step"><h3>Решение</h3><p>Клиент видит сумму и понимает, подходит ли ему услуга.</p></div>
            </div>
        </section>

        <section class="section" id="calculator">
            <div class="section-head">
                <p class="eyebrow">Калькулятор</p>
                <h2>Калькулятор внутри лендинга</h2>
                <p class="lead">Укажите параметры помещения и получите предварительную стоимость уборки до отправки заявки.</p>
            </div>

            <div class="calculator-section">
                <form class="calculator-card" method="post" action="/calculate#calculator">
                    <div class="form-grid">
                        <div>
                            <label for="area">Площадь, м2</label>
                            <input id="area" name="area" inputmode="decimal" value="{{Html(request?.Area.ToString(CultureInfo.InvariantCulture) ?? "58")}}">
                        </div>
                        <div>
                            <label for="objectType">Тип объекта</label>
                            <select id="objectType" name="objectType">
                                {{Option("Apartment", "Квартира", request?.ObjectType.ToString())}}
                                {{Option("Cottage", "Коттедж", request?.ObjectType.ToString())}}
                                {{Option("Office", "Офис", request?.ObjectType.ToString())}}
                                {{Option("Shop", "Магазин", request?.ObjectType.ToString())}}
                                {{Option("Warehouse", "Склад", request?.ObjectType.ToString())}}
                                {{Option("Production", "Производственное помещение", request?.ObjectType.ToString())}}
                            </select>
                        </div>
                        <div>
                            <label for="cleaningType">Тип уборки</label>
                            <select id="cleaningType" name="cleaningType">
                                {{Option("OneTime", "Разовая уборка", request?.CleaningType.ToString())}}
                                {{Option("Regular", "Регулярная уборка", request?.CleaningType.ToString())}}
                                {{Option("AfterRepair", "После ремонта", request?.CleaningType.ToString())}}
                                {{Option("AfterEmergency", "После происшествия", request?.CleaningType.ToString())}}
                                {{Option("DryCleaning", "Химчистка", request?.CleaningType.ToString())}}
                                {{Option("Disinfection", "Дезинфекция", request?.CleaningType.ToString())}}
                                {{Option("Industrial", "Промышленный клининг", request?.CleaningType.ToString())}}
                            </select>
                        </div>
                        <div>
                            <label for="urgency">Срочность</label>
                            <select id="urgency" name="urgency">
                                {{Option("NotUrgent", "Не срочно", request?.Urgency.ToString())}}
                                {{Option("Tomorrow", "Завтра", request?.Urgency.ToString())}}
                                {{Option("Today", "Сегодня", request?.Urgency.ToString())}}
                            </select>
                        </div>
                    </div>

                    <div class="checks">
                        <label class="check"><input type="checkbox" name="windows" {{Checked(request, "Мытье окон")}}> Мытье окон + 1200 руб.</label>
                        <label class="check"><input type="checkbox" name="furniture" {{Checked(request, "Чистка мебели")}}> Чистка мебели + 1800 руб.</label>
                        <label class="check"><input type="checkbox" name="kitchen" {{Checked(request, "Глубокая уборка кухни")}}> Глубокая уборка кухни + 1500 руб.</label>
                    </div>

                    <button class="button" type="submit">Рассчитать стоимость</button>
                </form>

                <aside class="result-card">
                    {{resultHtml}}
                </aside>
            </div>
        </section>

        <section class="section" id="contacts">
            <div class="section-head">
                <p class="eyebrow">Контакты</p>
                <h2>Контакты и заявка</h2>
                <p class="lead">Оставьте заявку после расчета, и менеджер уточнит детали уборки.</p>
            </div>
            <div class="contact-grid">
                <div class="contact-card">
                    <h3>CleanSpace</h3>
                    <p>Клининговая служба для квартир, офисов, торговых и складских помещений. Работаем по предварительному расчету и согласованному перечню услуг.</p>
                </div>
                <div class="contact-card">
                    <h3>Связаться с нами</h3>
                    <p>Телефон: +7 (3952) 55-12-34<br>Почта: hello@cleanspace.local<br>Адрес: г. Иркутск, ул. Рабочая, 12</p>
                </div>
            </div>
        </section>
    </main>

    <footer class="footer">
        <div class="footer-inner">
            <div>
                <strong>CleanSpace</strong>
                <span>Профессиональная уборка квартир, офисов и коммерческих помещений в Иркутске.</span>
            </div>
            <div>
                <strong>Навигация</strong>
                <a href="#services">Услуги</a>
                <a href="#process">Как работаем</a>
                <a href="#calculator">Калькулятор</a>
                <a href="#contacts">Контакты</a>
            </div>
            <div>
                <strong>Контакты</strong>
                <span>+7 (3952) 55-12-34</span>
                <span>hello@cleanspace.local</span>
                <span>Ежедневно с 8:00 до 21:00</span>
            </div>
        </div>
        <div class="footer-bottom">© 2026 CleanSpace. Все права защищены.</div>
    </footer>
</body>
</html>
""";
}

static string RenderEmptyResult()
{
    return """
<p class="eyebrow">Расчет еще не выполнен</p>
<h3>Введите параметры уборки</h3>
<p class="lead">После нажатия кнопки здесь появится итоговая стоимость и подробности расчета.</p>
""";
}

static string RenderResult(CalculationResult result)
{
    if (!result.IsSuccess)
    {
        var errors = string.Join("", result.Errors.Select(error => $"<li>{Html(error)}</li>"));
        return $"<p class=\"eyebrow\">Ошибка ввода</p><ul class=\"errors\">{errors}</ul>";
    }

    var rows = string.Join("", result.Breakdown.Select(item =>
        $"<div class=\"row\"><span>{Html(item.Name)}</span><span>{FormatBreakdownValue(item)}</span></div>"));

    return $"""
<p class="eyebrow">Результат расчета</p>
<div class="price">{result.TotalPrice:N0} руб.</div>
<div class="breakdown">{rows}</div>
""";
}

static string Option(string value, string label, string? current)
{
    var selected = value == current ? " selected" : string.Empty;
    return $"<option value=\"{value}\"{selected}>{Html(label)}</option>";
}

static string Checked(CalculationRequest? request, string serviceName)
{
    return request?.AdditionalServices.Any(service => service.Name == serviceName) == true
        ? "checked"
        : string.Empty;
}

static string FormatBreakdownValue(CostBreakdownItem item)
{
    if (item.Description.Contains("Коэффициент", StringComparison.OrdinalIgnoreCase))
    {
        return "× " + item.Value.ToString("0.##", CultureInfo.GetCultureInfo("ru-RU"));
    }

    return item.Value.ToString("N0", CultureInfo.GetCultureInfo("ru-RU"));
}

static string Html(string value)
{
    return WebUtility.HtmlEncode(value);
}
