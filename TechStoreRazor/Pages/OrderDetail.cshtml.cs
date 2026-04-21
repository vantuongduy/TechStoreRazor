using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;
using TechStoreRazor.Services;

namespace TechStoreRazor.Pages;

public class OrderDetailModel : PageModel
{
    private readonly OrderRepository _orderRepository;
    private readonly AuthService _authService;
    private readonly AccountRepository _accountRepository;

    public decimal MaDH { get; set; }
    public List<ChiTietDonHang> Items { get; set; } = new();
    public decimal Total => Items.Sum(x => x.ThanhTien);

    public OrderDetailModel(
        OrderRepository orderRepository,
        AuthService authService,
        AccountRepository accountRepository)
    {
        _orderRepository = orderRepository;
        _authService = authService;
        _accountRepository = accountRepository;
    }

    public IActionResult OnGet(decimal id)
    {
        var user = _authService.GetCurrentUser();
        if (user == null)
            return RedirectToPage("/Login");

        var customer = _accountRepository.GetCustomerByAccountId(user.MaTK);
        if (customer == null)
            return RedirectToPage("/Login");

        var userOrders = _orderRepository.GetByCustomer(customer.MaKH);
        var checkOrder = userOrders.FirstOrDefault(x => x.MaDH == id);

        if (checkOrder == null)
            return RedirectToPage("/Orders");

        MaDH = id;
        Items = _orderRepository.GetOrderDetails(id);

        return Page();
    }
}