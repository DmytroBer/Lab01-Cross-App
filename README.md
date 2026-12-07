# CrossApp
Наскрізний проєкт з крос-платформного програмування.

Предметна область: Склад. Сутності: Product, StockBatch, Warehouse, Movement.
Призначення: облік залишків товарів по партіях.

## Запуск
dotnet build
dotnet run --project src/Cli (в пам'яті) 
dotnet run --project src/Cli -- --file (збереження у файл).
Запуск із власним файлом: dotnet run --project src/Cli data/sample.json

## Середовище
.NET SDK 10.0, [Windows 10]

## Режими публікації
| Режим | RID | Розмір publish | Потрібен runtime |
| :--- | :--- | :--- | :--- |
| self-contained | win-x64 | ~70 МБ | ні |
| framework-dependent | win-x64 | ~0.2 МБ | так (.NET 10) |
| self-contained + SingleFile | win-x64 | ~70 МБ | ні |
| self-contained + Trimmed | win-x64 | ~19.3 | ні |

*Self-contained містить копію .NET runtime для конкретної RID, тому займає багато місця, але не вимагає встановленого .NET на машині користувача. Framework-dependent містить лише код застосунку, тому він малий, але потребує .NET 10.*


## Інваріанти доменної моделі (Склад)
* Ідентифікатор (`Id`), артикул (`Sku`), назва (`Name`) та одиниця виміру (`Unit`) товару не можуть бути порожніми або складатися лише з пробілів (`ArgumentException`).
* Початковий залишок товару під час створення не може бути від'ємним (`ArgumentOutOfRangeException`).
* Кількість товару при операціях приходу (`RegisterArrival`) та видачі (`Issue`) має бути строго більшою за нуль (`ArgumentOutOfRangeException`).
* Залишок товару на складі ніколи не може стати меншим за нуль — видача більшої кількості, ніж є в наявності, заборонена (`InvalidOperationException`).


## Інтерфейс сховища: ICatalogStore (Core.Abstractions).

## Реалізації: InMemoryCatalogStore (робота в пам'яті), FileCatalogStore (збереження у JSON через DTO), CachingCatalogStore (декоратор кешування).

## Сервіс: CatalogService (Core.Services).


### Короткий опис подій лабораторної №6
Подія: CatalogService.Changed (EventHandler<CatalogChangedEventArgs>) сповіщає про зміни Added, Received, Issued, Removed.

Підписники в Cli: локальний метод (лог у консоль та logs/app.log) і лямбда-лічильник із замиканням.

Делегати: FindAll(Func<Product, bool>) для пошуку та ImportBatch(..., Action<string>) для звіту про помилки імпорту.