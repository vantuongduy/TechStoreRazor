using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages.Admin;

public class CustomersModel : PageModel
{
    private readonly CustomerRepository _customerRepository;

    public List<KhachHang> Items { get; set; } = new();

    public CustomersModel(CustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public void OnGet()
    {
        Items = _customerRepository.GetAll();
    }
}