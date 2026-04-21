using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages.Admin;

public class ProductsModel : PageModel
{
    private readonly ProductRepository _productRepository;

    public List<SanPham> Items { get; set; } = new();

    public ProductsModel(ProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public void OnGet()
    {
        Items = _productRepository.GetAll();
    }
}