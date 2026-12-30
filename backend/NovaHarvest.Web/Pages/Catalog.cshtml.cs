using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class CatalogModel : PageModel
{
    public List<Surplus> Products { get; private set; } = [];
    public decimal TotalValue { get; private set; }
    public Dictionary<string, int> KgByCategory { get; private set; } = [];
    public string? Search { get; private set; }
    public string? Category { get; private set; }
    public string? Village { get; private set; }
    public bool HideSoldOut { get; private set; }



    public void OnGet(string? search, string? category, string? village, bool hideSoldOut)
    {
        Search = search;
        Category = category;
        Village = village;
        HideSoldOut = hideSoldOut;
        Products = Catalog.Search(search, category,village, hideSoldOut);
        
        TotalValue = Products.Sum(p => p.SurplusValue);

        KgByCategory = Products
        .GroupBy(s => s.Category)
        .ToDictionary(
            g => g.Key,
            g => g.Sum(s => s.NewAvailableKg)
        );
    }
}