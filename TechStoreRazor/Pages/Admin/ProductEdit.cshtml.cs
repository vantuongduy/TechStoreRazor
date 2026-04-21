using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages.Admin;

public class ProductEditModel : PageModel
{
    private readonly ProductRepository _productRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly SupplierRepository _supplierRepository;

    [BindProperty]
    public SanPham Input { get; set; } = new();

    public List<SelectListItem> CategoryOptions { get; set; } = new();
    public List<SelectListItem> SupplierOptions { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public ProductEditModel(
        ProductRepository productRepository,
        CategoryRepository categoryRepository,
        SupplierRepository supplierRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _supplierRepository = supplierRepository;
    }

    public IActionResult OnGet(decimal id)
    {
        LoadDropdowns();

        var sp = _productRepository.GetById(id);
        if (sp == null)
            return RedirectToPage("/Admin/Products");

        Input = sp;
        return Page();
    }

    public IActionResult OnPost()
    {
        LoadDropdowns();

        if (!ModelState.IsValid)
            return Page();

        _productRepository.Update(Input);
        SuccessMessage = "Cập nhật sản phẩm thành công.";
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