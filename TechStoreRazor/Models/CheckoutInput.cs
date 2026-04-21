using System.ComponentModel.DataAnnotations;

namespace TechStoreRazor.Models;

public class CheckoutInput
{
    [Required]
    public string TenNguoiNhan { get; set; } = "";

    [Required]
    public string SoDienThoai { get; set; } = "";

    [Required]
    public string DiaChiGiaoHang { get; set; } = "";

    public string GhiChu { get; set; } = "";
}