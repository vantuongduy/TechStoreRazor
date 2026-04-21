using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages.Admin;

public class CategoriesModel : PageModel
{
    private readonly CategoryRepository _categoryRepository;

    public List<DanhMuc> Items { get; set; } = new();

    public CategoriesModel(CategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public void OnGet()
    {
        Items = _categoryRepository.GetAll();
    }
}