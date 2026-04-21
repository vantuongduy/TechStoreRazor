using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages.Admin;

public class OrderDetailModel : PageModel
{
    private readonly OrderRepository _orderRepository;

    public decimal MaDH { get; set; }
    public List<ChiTietDonHang> Items { get; set; } = new();
    public decimal Total => Items.Sum(x => x.ThanhTien);

    public OrderDetailModel(OrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public IActionResult OnGet(decimal id)
    {
        MaDH = id;
        Items = _orderRepository.GetOrderDetails(id);
        return Page();
    }
}