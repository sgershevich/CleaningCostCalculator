# CleaningCostCalculatorProject

Учебный проект для практики: NuGet-пакет `CleaningCostCalculator`, демонстрационный сайт клининга и проверки расчетной логики.

## Состав проекта

- `src/CleaningCostCalculator` - библиотека классов, из которой собирается NuGet-пакет.
- `demo/CleaningCostCalculator.Demo` - лендинг клининговой компании с встроенным калькулятором.
- `tests/CleaningCostCalculator.Tests` - консольный проект с проверками расчетных сценариев.
- `artifacts` - папка, куда собирается файл `.nupkg`.

## Что показывать преподавателю

Основной продукт - NuGet-пакет `CleaningCostCalculator`. Демонстрационный сайт показывает, как этот пакет подключается к рабочему сайту клининга: пользователь находится на лендинге, вводит параметры уборки, а сайт вызывает библиотеку и показывает рассчитанную стоимость.

## Как открыть проект

1. Открой папку `CleaningCostCalculatorProject` в Visual Studio, Rider или VS Code.
2. Если открываешь через Visual Studio/Rider, выбирай файл `CleaningCostCalculatorProject.slnx`.
3. Если работаешь через терминал, команды ниже нужно выполнять из этой папки.

## Как запустить сайт-демо

Самый простой способ - дважды нажать файл:

```text
run-demo.cmd
```

Или выполнить команду:

```powershell
& "C:\Program Files\dotnet\dotnet.exe" run --project demo\CleaningCostCalculator.Demo --urls "http://127.0.0.1:5123"
```

После запуска открой в браузере:

```text
http://127.0.0.1:5123
```

Чтобы остановить сайт, вернись в терминал и нажми `Ctrl+C`.

## Как запустить проверки

```powershell
.\run-tests.cmd
```

Или:

```powershell
& "C:\Program Files\dotnet\dotnet.exe" run --project tests\CleaningCostCalculator.Tests
```

## Как собрать NuGet-пакет

```powershell
.\build-package.cmd
```

Или:

```powershell
& "C:\Program Files\dotnet\dotnet.exe" pack src\CleaningCostCalculator -c Release -o artifacts
```

После сборки файл пакета появится в папке `artifacts`, например:

```text
artifacts\CleaningCostCalculator.1.0.0.nupkg
```

## Как подключить пакет к другому проекту

```powershell
& "C:\Program Files\dotnet\dotnet.exe" nuget add source "путь_к_папке_artifacts" --name LocalCleaningPackages
& "C:\Program Files\dotnet\dotnet.exe" add package CleaningCostCalculator --source LocalCleaningPackages
```

Для защиты достаточно показать три вещи: пакет собирается в `.nupkg`, сайт подключает библиотеку как зависимость, расчет выполняется внутри блока лендинга.
