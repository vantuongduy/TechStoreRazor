using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages.Admin;

public class ProductCreateModel : PageModel
{
    private readonly ProductRepository _productRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly SupplierRepository _supplierRepository;

    [BindProperty]
    public SanPham Input { get; set; } = new();

    public List<SelectListItem> CategoryOptions { get; set; } = new();
    public List<SelectListItem> SupplierOptions { get; set; } = new();

    public ProductCreateModel(
        ProductRepository productRepository,
        CategoryRepository categoryRepository,
        SupplierRepository supplierRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _supplierRepository = supplierRepository;
    }

    public void OnGet()
    {
        LoadDropdowns();
    }

    public IActionResult OnPost()
    {
        LoadDropdowns();

        if (!ModelState.IsValid)
            return Page();

        _productRepository.Create(Input);
        return RedirectToPage("/Admin/Products");
    }

    private void LoadDropdowns()
    {
        CategoryOptions = _categoryRepository.GetAll()
            .Select(x => new SelectListItem
            {
                Value = x.MaDanhMuc.ToString(),
                Text = x.TenDanhMuc
            }).ToList();

        SupplierOptions = _supplierRepository.GetAll()
            .Select(x => new SelectListItem
            {
                Value = x.MaNCC.ToString(),
                Text = x.TenNCC
            }).ToList();
    }
}