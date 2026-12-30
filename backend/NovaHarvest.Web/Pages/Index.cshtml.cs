using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class IndexModel : PageModel
{
    public int ProductCount { get; private set; }
    public int AvailableCount { get; private set; }
    public int LastKgCount { get; private set; }
    public int SoldOutCount { get; private set; }
    public decimal CatalogValue { get; private set; }
    public Surplus? MostUrgent { get; private set; }
    public void OnGet()
    {
        ProductCount = Catalog.Products.Count;
        AvailableCount = Catalog.CountByStatus("Disponible");
        LastKgCount = Catalog.CountByStatus("¡Últimos kilos!");
        SoldOutCount = Catalog.CountByStatus("Agotado");

        CatalogValue = Catalog.TotalValue();

        MostUrgent = Catalog.MostUrgent();
    }

}