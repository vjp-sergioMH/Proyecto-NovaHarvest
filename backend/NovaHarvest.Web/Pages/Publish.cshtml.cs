using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

public class PublishModel : PageModel
{
    [BindProperty]
    [Display(Name = "Nombre ")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(40, ErrorMessage = "El nombre no puede tener más de {1} caracteres.")]
    public string Product { get; set; } = "";

    [BindProperty]
    [Display(Name = "Categoría ")]
    public string Category { get; set; } = "";

    [BindProperty]
    [Display(Name = "Productor ")]
    [Required(ErrorMessage = "El productor es obligatorio.")]
    [StringLength(60, ErrorMessage = "El productor no puede tener más de {1} caracteres.")]
    public string Producer { get; set; } = "";

    [BindProperty]
    [Display(Name = "Pueblo ")]
    public string Village { get; set; } = "";

    [BindProperty]
    [Display(Name = "Fecha Cosecha ")]
    public DateTime HarvestDate { get; set; } = DateTime.Today;

    [BindProperty]
    [Display(Name = "Kilos ")]
    [Range(1, 50000, ErrorMessage = "Los kilos deben estar entre {1} y {2} kg.")]
    public int Kg { get; set; }

    [BindProperty]
    [Display(Name = "Precio por Kg ")]
    [Range(0.5, 50, ErrorMessage = "El precio por kg debe estar entre {1} y {2} kg.")]
    public decimal PricePerKg { get; set; }

    [BindProperty]
    [Display(Name = "Nota ")]
    [StringLength(200, ErrorMessage = "La nota no puede tener más de {1} caracteres.")]
    public string? Note { get; set; }

    public IActionResult OnPost()
    {
        if (Catalog.NameExists(Product))
        {
            ModelState.AddModelError(nameof(Product), "Ya existe un producto con ese nombre.");
        }

        if (HarvestDate.Date < DateTime.Today.AddDays(-7) || HarvestDate.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(HarvestDate), "La fecha de cosecha debe estar entre hace 7 días y hoy.");
        }

        if (!Catalog.Categories.Contains(Category))
        {
            ModelState.AddModelError(nameof(Category), "La categoría no existe.");
        }

        if (!Catalog.Villages.Contains(Village))
        {
            ModelState.AddModelError(nameof(Village), "El pueblo no existe.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        Catalog.Add(Product, Category, Producer, Village, HarvestDate, Kg, PricePerKg, Note ?? "");
        return RedirectToPage("/Catalog");

    }

}