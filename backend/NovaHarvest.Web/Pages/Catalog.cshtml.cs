using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class CatalogModel : PageModel
{
    public List<Surplus> Products { get; private set; } = [];
    public decimal TotalValue { get; private set; }
    public Dictionary<string, int> KgByCategory { get; private set; } = [];

    public void OnGet()
    {
        Products = Catalog.Products;
        TotalValue = Products.Sum(p => p.SurplusValue);

        KgByCategory = Products
        .GroupBy(s => s.Category)
        .ToDictionary(
            g => g.Key,
            g => g.Sum(s => s.NewAvailableKg)
        );
    }
}