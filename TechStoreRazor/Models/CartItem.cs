namespace TechStoreRazor.Models;

public class CartItem
{
    public decimal MaSP { get; set; }
    public string TenSP { get; set; } = "";
    public decimal Gia { get; set; }
    public int SoLuong { get; set; }
    public string HinhAnh { get; set; } = "/images/products/default.png";
    public decimal ThanhTien => Gia * SoLuong;
}