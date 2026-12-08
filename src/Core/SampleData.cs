using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IReadOnlyList<Product> Products()
    {
        var items = new[]
        {
            Product.Create("P-001", "SKU-001", "Кабель ВВГнг 3х2.5", "м", 120),
            Product.Create("P-002", "SKU-002", "Кабель UTP cat5e", "м", 95),
            Product.Create("P-003", "SKU-003", "Гофротруба d20", "м", 80),
            Product.Create("P-004", "SKU-004", "Кабель-канал 40х25", "м", 45),
            Product.Create("P-005", "SKU-005", "Автомат 1П 16А", "шт", 34),
            Product.Create("P-006", "SKU-006", "Автомат 1П 25А", "шт", 28),
            Product.Create("P-007", "SKU-007", "ПЗВ 2П 40А 30мА", "шт", 5),    // дефіцит < 10
            Product.Create("P-008", "SKU-008", "Розетка подвійна", "шт", 60),
            Product.Create("P-009", "SKU-009", "Вимикач одноклавішний", "шт", 52),
            Product.Create("P-010", "SKU-010", "Щит розподільчий 24м", "шт", 2), // дефіцит < 10
            Product.Create("P-011", "SKU-011", "Світильник LED 36W", "шт", 19),
            Product.Create("P-012", "SKU-012", "Стяжки кабельні 200мм", "уп", 40),
            Product.Create("P-013", "SKU-013", "Клеми WAGO 221-413", "уп", 25),
            Product.Create("P-014", "SKU-014", "Гільзи сполучні 16мм", "уп", 8), // дефіцит < 10
            Product.Create("P-015", "SKU-015", "Дріт в'язальний 1.2мм", "кг", 30),
            Product.Create("P-016", "SKU-016", "Електроди АНО-21 3мм", "кг", 18),
            Product.Create("P-017", "SKU-017", "Припій ПОС-61", "кг", 12)
        };

        foreach (var item in items)
            item.ChangeStatus(ProductStatus.Active);

        return items;
    }
}