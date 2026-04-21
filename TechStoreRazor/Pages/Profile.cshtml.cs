using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;
using TechStoreRazor.Services;

namespace TechStoreRazor.Pages;

public class ProfileModel : PageModel
{
    private readonly AuthService _authService;
    private readonly AccountRepository _accountRepository;

    public KhachHang? Customer { get; set; }

    public ProfileModel(AuthService authService, AccountRepository accountRepository)
    {
        _authService = authService;
        _accountRepository = accountRepository;
    }

    public IActionResult OnGet()
    {
        var user = _authService.GetCurrentUser();
        if (user == null) return RedirectToPage("/Login");

        Customer = _accountRepository.GetCustomerByAccountId(user.MaTK);
        return Page();
    }
}