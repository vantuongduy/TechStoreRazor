namespace TechStoreRazor.Models;

public class DonHang
{
    public decimal MaDH { get; set; }
    public decimal MaKH { get; set; }
    public string TenKH { get; set; } = "";
    public DateTime NgayDat { get; set; }
    public decimal TongTien { get; set; }
    public string TrangThai { get; set; } = "";
}