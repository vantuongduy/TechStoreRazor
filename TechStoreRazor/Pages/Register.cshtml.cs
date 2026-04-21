using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages;

public class RegisterModel : PageModel
{
    private readonly AccountRepository _accountRepository;

    [BindProperty]
    public RegisterInput Input { get; set; } = new();

    public string ErrorMessage { get; set; } = "";

    public RegisterModel(AccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        if (_accountRepository.UsernameExists(Input.TenDangNhap))
        {
            ErrorMessage = "Tên đăng nhập đã tồn tại";
            return Page();
        }

        _accountRepository.Register(Input);
        return RedirectToPage("/Login");
    }
}