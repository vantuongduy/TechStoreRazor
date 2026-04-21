namespace TechStoreRazor.Models;

public class TaiKhoan
{
    public decimal MaTK { get; set; }
    public string TenDangNhap { get; set; } = "";
    public string MatKhau { get; set; } = "";
    public string VaiTro { get; set; } = "USER";
}