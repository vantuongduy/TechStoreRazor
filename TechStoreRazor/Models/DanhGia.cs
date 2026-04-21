namespace TechStoreRazor.Models;

public class DanhGia
{
    public decimal MaDanhGia { get; set; }
    public decimal MaSP { get; set; }
    public string TenKH { get; set; } = "";
    public int SoSao { get; set; }
    public string NoiDung { get; set; } = "";
    public DateTime NgayDanhGia { get; set; }
}