using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;
using TechStoreRazor.Services;

namespace TechStoreRazor.Pages;

public class CheckoutModel : PageModel
{
    private readonly CartService _cartService;
    private readonly OrderRepository _orderRepository;
    private readonly AuthService _authService;
    private readonly AccountRepository _accountRepository;

    [BindProperty]
    public CheckoutInput Input { get; set; } = new();

    public List<CartItem> CartItems { get; set; } = new();

    public decimal Total => CartItems.Sum(x => x.ThanhTien);

    public CheckoutModel(
        CartService cartService,
        OrderRepository orderRepository,
        AuthService authService,
        AccountRepository accountRepository)
    {
        _cartService = cartService;
        _orderRepository = orderRepository;
        _authService = authService;
        _accountRepository = accountRepository;
    }

    public IActionResult OnGet()
    {
        CartItems = _cartService.GetCart();

        if (!CartItems.Any())
            return RedirectToPage("/Cart");

        var user = _authService.GetCurrentUser();
        if (user == null)
            return RedirectToPage("/Login");

        var customer = _accountRepository.GetCustomerByAccountId(user.MaTK);
        if (customer != null)
        {
            Input.TenNguoiNhan = customer.TenKH;
            Input.SoDienThoai = customer.SDT;
            Input.DiaChiGiaoHang = customer.DiaChi;
        }

        return Page();
    }

    public IActionResult OnPost()
    {
        CartItems = _cartService.GetCart();

        if (!CartItems.Any())
            return RedirectToPage("/Cart");

        var user = _authService.GetCurrentUser();
        if (user == null)
            return RedirectToPage("/Login");

        var customer = _accountRepository.GetCustomerByAccountId(user.MaTK);
        if (customer == null)
            return RedirectToPage("/Login");

        _orderRepository.CreateOrder(customer.MaKH, CartItems);
        _cartService.Clear();

        return RedirectToPage("/Orders");
    }
}