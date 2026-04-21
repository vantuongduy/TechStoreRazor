using System.ComponentModel.DataAnnotations;

namespace TechStoreRazor.Models;

public class RegisterInput
{
    [Required]
    public string TenKH { get; set; } = "";

    [Required]
    public string SDT { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string DiaChi { get; set; } = "";

    [Required]
    public string TenDangNhap { get; set; } = "";

    [Required]
    public string MatKhau { get; set; } = "";
}