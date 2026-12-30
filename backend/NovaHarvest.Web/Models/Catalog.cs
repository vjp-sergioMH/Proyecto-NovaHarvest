namespace NovaHarvest.Web.Models;

public static class Catalog
{
    public static readonly string[] Categories = ["Fruta", "Frutos secos", "Hortalizas"];
    public static readonly string[] Villages = ["Cabezuela del Valle", "Jerte", "Navaconcejo", "Piornal", "Tornavacas", "Valdastillas"];
    public static List<Surplus> Products { get; } =
    [
        new Surplus{
            Id = 1,
            Product = "Cereza Picota",
            Category = "Fruta",
            Producer = "Huerta Los Castaños",
            Village = "Cabezuela del Valle",
            HarvestDate = DateTime.Today.AddDays(-2),
            AvailableKg = 343,
            ReservedKg = 120,
            PricePerKg = 3.20m,
            Note = "<b>Recoger antes de las 14:00</b>"
        },
        new Surplus{
            Id = 2,
            Product = "Castaña",
            Category = "Frutos secos",
            Producer = "Finca El Robledo",
            Village = "Piornal",
            HarvestDate = DateTime.Today.AddDays(-6),
            AvailableKg = 180,
            ReservedKg = 150,
            PricePerKg = 2.80m
        },
        new Surplus{
            Id = 3,
            Product = "Higo",
            Category = "Fruta",
            Producer = "Casa Tomasa",
            Village = "Navaconcejo",
            HarvestDate = DateTime.Today.AddDays(-1),
            AvailableKg = 60,
            ReservedKg = 60,
            PricePerKg = 4.50m,
            Note = "Muy maduros: ideales para mermelada"
        },
        new Surplus{
            Id = 4,
            Product = "Ciruela Claudia",
            Category = "Fruta",
            Producer = "Huerta Los Castaños",
            Village = "Cabezuela del Valle",
            HarvestDate = DateTime.Today.AddDays(-5),
            AvailableKg = 95,
            ReservedKg = 20,
            PricePerKg = 1.90m
        },
        new Surplus{
            Id = 5,
            Product = "Pimiento",
            Category = "Hortalizas",
            Producer = "Hermanos Sánchez",
            Village = "Jerte",
            HarvestDate = DateTime.Today.AddDays(-3),
            AvailableKg = 120,
            ReservedKg = 0,
            PricePerKg = 1.40m,
            Note = "Calibre pequeño"
        },
        new Surplus{
            Id = 6,
            Product = "Nuez",
            Category = "Frutos secos",
            Producer = "Finca El Robledo",
            Village = "Tornavacas",
            HarvestDate = DateTime.Today,
            AvailableKg = 45,
            ReservedKg = 5,
            PricePerKg = 6.00m
        },

    ];

    public static Surplus? FindById(int id) => Products.FirstOrDefault(p => p.Id == id);
    public static int CountProducts() => Products.Count;
    public static int CountByStatus(string status) =>
    Products.Count(p => p.Status == status);
    public static decimal TotalValue() =>
    Products.Sum(p => p.NewAvailableKg * p.SurplusPrice);
    public static Surplus? MostUrgent() => Products
    .Where(p => p.NewAvailableKg > 0)
    .OrderBy(p => p.DaysToConsume)
    .FirstOrDefault();
    public static List<Surplus> Search(string? text, string? category, string? village, bool hideSoldOut) =>
        Products
        .Where(p => string.IsNullOrWhiteSpace(text)
        || p.Product.Contains(text, StringComparison.CurrentCultureIgnoreCase))
        .Where(p => string.IsNullOrEmpty(category) || p.Category == category)
        .Where(p => string.IsNullOrEmpty(village) || p.Village == village)
        .Where(p => !hideSoldOut || p.Status != "Agotado")
        .ToList();

    public static Surplus Add(string product, string category, string producer, string village, DateTime harvestDate, int kg, decimal pricePerKg, string note)
    {
        int id = Products.Count == 0 ? 1 : Products.Max(p => p.Id) + 1;
        Surplus surplus = new Surplus
        {
            Id = id,
            Product = product,
            Category = category,
            Producer = producer,
            Village = village,
            HarvestDate = harvestDate,
            AvailableKg = kg,
            ReservedKg = 0,
            PricePerKg = pricePerKg,
            Note = note
        };

        Products.Add(surplus);
        return surplus;
    }

    public static bool NameExists(string name) =>
        Products.Any(p => p.Product.Equals(name, StringComparison.CurrentCultureIgnoreCase));
}