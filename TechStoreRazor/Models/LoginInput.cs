using System.ComponentModel.DataAnnotations;

namespace TechStoreRazor.Models;

public class LoginInput
{
    [Required]
    public string TenDangNhap { get; set; } = "";

    [Required]
    public string MatKhau { get; set; } = "";
}