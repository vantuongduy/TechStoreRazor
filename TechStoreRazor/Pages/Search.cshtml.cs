using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages;

public class SearchModel : PageModel
{
    private readonly ProductRepository _productRepository;

    [BindProperty(SupportsGet = true)]
    public string Keyword { get; set; } = "";

    public List<SanPham> Items { get; set; } = new();

    public SearchModel(ProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public void OnGet()
    {
        var all = _productRepository.GetAll();

        if (string.IsNullOrWhiteSpace(Keyword))
            Items = all;
        else
            Items = all
                .Where(x => x.TenSP.Contains(Keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
    }
}