using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;
using TechStoreRazor.Services;

namespace TechStoreRazor.Pages;

public class OrdersModel : PageModel
{
    private readonly OrderRepository _orderRepository;
    private readonly AuthService _authService;
    private readonly AccountRepository _accountRepository;

    public List<DonHang> Items { get; set; } = new();

    public Dictionary<decimal, List<ChiTietDonHang>> OrderDetailsMap { get; set; } = new();

    public OrdersModel(
        OrderRepository orderRepository,
        AuthService authService,
        AccountRepository accountRepository)
    {
        _orderRepository = orderRepository;
        _authService = authService;
        _accountRepository = accountRepository;
    }

    public IActionResult OnGet()
    {
        var user = _authService.GetCurrentUser();
        if (user == null)
            return RedirectToPage("/Login");

        var customer = _accountRepository.GetCustomerByAccountId(user.MaTK);
        if (customer == null)
            return RedirectToPage("/Login");

        Items = _orderRepository.GetByCustomer(customer.MaKH);

        foreach (var order in Items)
        {
            OrderDetailsMap[order.MaDH] = _orderRepository.GetOrderDetails(order.MaDH);
        }

        return Page();
    }
}