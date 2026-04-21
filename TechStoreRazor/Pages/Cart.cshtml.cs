using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Models;
using TechStoreRazor.Services;

namespace TechStoreRazor.Pages;

public class CartModel : PageModel
{
    private readonly CartService _cartService;

    public List<CartItem> Items { get; set; } = new();
    public decimal Total => Items.Sum(x => x.ThanhTien);

    public CartModel(CartService cartService)
    {
        _cartService = cartService;
    }

    public void OnGet()
    {
        Items = _cartService.GetCart();
    }

    public IActionResult OnGetIncrease(decimal id)
    {
        _cartService.Increase(id);
        return RedirectToPage();
    }

    public IActionResult OnGetDecrease(decimal id)
    {
        _cartService.Decrease(id);
        return RedirectToPage();
    }

    public IActionResult OnGetRemove(decimal id)
    {
        _cartService.Remove(id);
        return RedirectToPage();
    }
}