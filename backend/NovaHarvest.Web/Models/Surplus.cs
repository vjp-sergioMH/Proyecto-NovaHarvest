namespace NovaHarvest.Web.Models;

public class Surplus
{
    public int Id { get; set; }
    public required string Category { get; set; }
    public required string Product { get; set; }

    public required string Producer { get; set; }

    public required string Village { get; set; }

    public DateTime HarvestDate { get; set; }

    public int AvailableKg { get; set; }

    public int ReservedKg { get; set; }

    public decimal PricePerKg { get; set; }

    public string? Note { get; set; }

    private const int ShelfLifeDays = 7;
    private const int LowStockKg = 50;
    private const decimal SurplusDiscount = 0.30m;
    private const int BoxKg = 5;

    public int NewAvailableKg => AvailableKg - ReservedKg;

    public DateTime ConsumeDate => HarvestDate.Date.AddDays(ShelfLifeDays);

    public int DaysToConsume => (ConsumeDate - DateTime.Today).Days;

    public decimal SurplusPrice => PricePerKg * (1 - SurplusDiscount);

    public int Boxes => NewAvailableKg / BoxKg;

    public int RestKg => NewAvailableKg % BoxKg;

    public decimal SurplusValue => NewAvailableKg * SurplusPrice;

    public string Status => NewAvailableKg switch
    {
        0 => "Agotado",
        < LowStockKg => "¡Últimos kilos!",
        _ => "Disponible"
    };

    public bool SoldOut => NewAvailableKg == 0;

    public bool Urgent => DaysToConsume <= 2 && NewAvailableKg > 0;
}