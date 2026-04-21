using TechStoreRazor.Models;

namespace TechStoreRazor.Services;

public class CartService
{
    private readonly SessionService _sessionService;
    private const string CartKey = "CART";

    public CartService(SessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public List<CartItem> GetCart()
    {
        return _sessionService.Get<List<CartItem>>(CartKey) ?? new List<CartItem>();
    }

    public void SaveCart(List<CartItem> cart)
    {
        _sessionService.Set(CartKey, cart);
    }

    public void AddToCart(SanPham sp, int quantity = 1)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.MaSP == sp.MaSP);

        if (item == null)
        {
            cart.Add(new CartItem
            {
                MaSP = sp.MaSP,
                TenSP = sp.TenSP,
                Gia = sp.Gia,
                SoLuong = quantity,
                HinhAnh = string.IsNullOrWhiteSpace(sp.HinhAnh) ? "/images/products/default.png" : sp.HinhAnh
            });
        }
        else
        {
            item.SoLuong += quantity;
        }

        SaveCart(cart);
    }

    public void Remove(decimal maSP)
    {
        var cart = GetCart();
        cart.RemoveAll(x => x.MaSP == maSP);
        SaveCart(cart);
    }

    public void Increase(decimal maSP)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.MaSP == maSP);
        if (item != null)
        {
            item.SoLuong++;
            SaveCart(cart);
        }
    }

    public void Decrease(decimal maSP)
    {
        var cart = GetCart();
        var item = cart.FirstOrDefault(x => x.MaSP == maSP);
        if (item != null)
        {
            item.SoLuong--;
            if (item.SoLuong <= 0)
                cart.Remove(item);
            SaveCart(cart);
        }
    }

    public decimal GetTotal()
    {
        return GetCart().Sum(x => x.ThanhTien);
    }

    public void Clear()
    {
        _sessionService.Remove(CartKey);
    }
}