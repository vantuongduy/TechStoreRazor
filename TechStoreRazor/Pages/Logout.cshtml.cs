using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Services;

namespace TechStoreRazor.Pages;

public class LogoutModel : PageModel
{
    private readonly AuthService _authService;

    public LogoutModel(AuthService authService)
    {
        _authService = authService;
    }

    public IActionResult OnGet()
    {
        _authService.SignOut();
        return RedirectToPage("/Index");
    }
}