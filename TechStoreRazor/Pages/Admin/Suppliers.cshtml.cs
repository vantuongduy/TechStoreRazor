using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages.Admin;

public class SuppliersModel : PageModel
{
    private readonly SupplierRepository _supplierRepository;

    public List<NhaCungCap> Items { get; set; } = new();

    public SuppliersModel(SupplierRepository supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public void OnGet()
    {
        Items = _supplierRepository.GetAll();
    }
}