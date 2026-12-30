using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;
namespace NovaHarvest.Web.Pages;

public class SurplusModel : PageModel
{
    private const decimal SurplusDiscount = 0.30m;

    private const int BoxKg = 5;

    private const int ShelfLifeDays = 7;

    private const int LowStockKg = 50;

    public Surplus Surplus { get; private set; } = null!;

    public int DaysToConsume { get; private set; }

    public DateTime ConsumeDate { get; private set; }

    public decimal SurplusPrice { get; private set; }

    public int NewAvailableKg { get; private set; }

    public int Boxes { get; private set; }

    public int RestKg { get; private set; }

    public decimal SurplusValue { get; private set; }

    public string? Status { get; private set; }

    public bool SoldOut { get; private set; }

    public IActionResult OnGet(int id)
    {
        Surplus? product = Catalog.FindById(id);

        if (product is null)
        {
            return NotFound();
        }
        
        Surplus = product;

        NewAvailableKg = Surplus.AvailableKg - Surplus.ReservedKg;

        ConsumeDate = Surplus.HarvestDate.AddDays(ShelfLifeDays);

        DaysToConsume = (ConsumeDate - DateTime.Today).Days;

        SurplusPrice = Surplus.PricePerKg * (1 - SurplusDiscount);

        Boxes = NewAvailableKg / BoxKg;

        RestKg = NewAvailableKg % BoxKg;

        SurplusValue = NewAvailableKg * SurplusPrice;

        if (NewAvailableKg == 0)
        {
            Status = "Agotado";
            SoldOut = true;
        }
        else if (NewAvailableKg < LowStockKg)
        {
            Status = "¡Últimos kilos!";
        }
        else
        {
            Status = "Disponible";
        }

        return Page();

    }
}