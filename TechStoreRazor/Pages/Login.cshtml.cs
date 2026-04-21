using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;
using TechStoreRazor.Services;

namespace TechStoreRazor.Pages;

public class LoginModel : PageModel
{
    private readonly AccountRepository _accountRepository;
    private readonly AuthService _authService;

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public string ErrorMessage { get; set; } = "";

    public LoginModel(AccountRepository accountRepository, AuthService authService)
    {
        _accountRepository = accountRepository;
        _authService = authService;
    }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        var user = _accountRepository.Login(Input.TenDangNhap, Input.MatKhau);
        if (user == null)
        {
            ErrorMessage = "Sai tên đăng nhập hoặc mật khẩu";
            return Page();
        }

        _authService.SignIn(user);

        if (user.VaiTro == "ADMIN")
            return RedirectToPage("/Admin/Dashboard");

        return RedirectToPage("/Index");
    }
}