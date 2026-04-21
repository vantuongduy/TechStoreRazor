using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;
using TechStoreRazor.Services;

namespace TechStoreRazor.Pages;

public class ShopModel : PageModel
{
    private readonly ProductRepository _productRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly CartService _cartService;

    public List<SanPham> Products { get; set; } = new();
    public List<DanhMuc> Categories { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public decimal? CategoryId { get; set; }

    [TempData]
    public string? SuccessMessage { get; set; }

    public ShopModel(
        ProductRepository productRepository,
        CategoryRepository categoryRepository,
        CartService cartService)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _cartService = cartService;
    }

    public void OnGet()
    {
        LoadData();
    }

    public IActionResult OnPostAddToCart(decimal maSP, decimal? categoryId)
    {
        var sp = _productRepository.GetById(maSP);
        if (sp != null)
        {
            _cartService.AddToCart(sp);
            SuccessMessage = $"Đã thêm \"{sp.TenSP}\" vào giỏ hàng thành công.";
        }

        return RedirectToPage(new { categoryId });
    }

    private void LoadData()
    {
        Categories = _categoryRepository.GetAll();
        var all = _productRepository.GetAll();

        if (CategoryId.HasValue)
            Products = all.Where(x => x.MaDanhMuc == CategoryId.Value).ToList();
        else
            Products = all;
    }
}