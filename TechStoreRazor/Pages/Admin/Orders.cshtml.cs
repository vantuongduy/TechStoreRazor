using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages.Admin;

public class OrdersModel : PageModel
{
    private readonly OrderRepository _orderRepository;

    public List<DonHang> Items { get; set; } = new();

    public OrdersModel(OrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public void OnGet()
    {
        Items = _orderRepository.GetAll();
    }

    public IActionResult OnPostUpdateStatus(decimal maDH, string trangThai)
    {
        _orderRepository.UpdateStatusByPackage(maDH, trangThai);
        return RedirectToPage();
    }
}