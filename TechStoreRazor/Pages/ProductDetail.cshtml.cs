using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;
using TechStoreRazor.Services;

namespace TechStoreRazor.Pages;

public class ProductDetailModel : PageModel
{
    private readonly ProductRepository _productRepository;
    private readonly CartService _cartService;

    [BindProperty]
    public SanPham? Product { get; set; }

    public ProductDetailModel(ProductRepository productRepository, CartService cartService)
    {
        _productRepository = productRepository;
        _cartService = cartService;
    }

    public IActionResult OnGet(decimal id)
    {
        Product = _productRepository.GetById(id);
        if (Product == null) return NotFound();
        return Page();
    }

    public IActionResult OnPost()
    {
        if (Product != null)
        {
            var sp = _productRepository.GetById(Product.MaSP);
            if (sp != null)
            {
                _cartService.AddToCart(sp);
            }
        }
        return RedirectToPage("/Cart");
    }
}