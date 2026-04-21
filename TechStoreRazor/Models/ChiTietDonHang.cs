namespace TechStoreRazor.Models;

public class ChiTietDonHang
{
    public decimal MaDH { get; set; }
    public decimal MaSP { get; set; }
    public string TenSP { get; set; } = "";
    public string HinhAnh { get; set; } = "/images/products/default.png";
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien => SoLuong * DonGia;
}