namespace TechStoreRazor.Models;

public class SanPham
{
    public decimal MaSP { get; set; }
    public string TenSP { get; set; } = "";
    public decimal Gia { get; set; }
    public decimal SoLuongTon { get; set; }
    public string ThuongHieu { get; set; } = "";
    public decimal MaDanhMuc { get; set; }
    public string TenDanhMuc { get; set; } = "";
    public decimal MaNCC { get; set; }
    public string TenNCC { get; set; } = "";
    public string HinhAnh { get; set; } = "/images/products/default.png";
    public string MoTa { get; set; } = "";
}