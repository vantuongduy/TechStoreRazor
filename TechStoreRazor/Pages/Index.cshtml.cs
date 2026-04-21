using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;
using TechStoreRazor.Services;

namespace TechStoreRazor.Pages;

public class IndexModel : PageModel
{
    private readonly ProductRepository _productRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly CartService _cartService;

    public List<SanPham> FeaturedProducts { get; set; } = new();
    public List<SanPham> Top5Products { get; set; } = new();

    public List<SanPham> Laptop { get; set; } = new();
    public List<SanPham> DienThoai { get; set; } = new();
    public List<SanPham> ManHinh { get; set; } = new();
    public List<SanPham> LinhKien { get; set; } = new();

    public List<DanhMuc> Categories { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public IndexModel(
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

    public IActionResult OnPostAddToCart(decimal maSP)
    {
        var sp = _productRepository.GetById(maSP);
        if (sp != null)
        {
            _cartService.AddToCart(sp);
            SuccessMessage = $"Đã thêm \"{sp.TenSP}\" vào giỏ hàng thành công.";
        }

        return RedirectToPage();
    }

    private void LoadData()
    {
        var all = _productRepository.GetAll();

        Categories = _categoryRepository.GetAll();

        FeaturedProducts = all.Take(8).ToList();
        Top5Products = _productRepository.GetTop5ByRowNum();

        Laptop = all.Where(x => x.TenDanhMuc.Contains("Laptop")).Take(4).ToList();
        DienThoai = all.Where(x => x.TenDanhMuc.Contains("Điện thoại")).Take(4).ToList();
        ManHinh = all.Where(x => x.TenDanhMuc.Contains("Màn hình")).Take(4).ToList();
        LinhKien = all.Where(x =>
            x.TenDanhMuc.Contains("Chuột") ||
            x.TenDanhMuc.Contains("Bàn phím") ||
            x.TenDanhMuc.Contains("Ổ cứng SSD") ||
            x.TenDanhMuc.Contains("Phụ kiện")
        ).Take(4).ToList();
    }
}