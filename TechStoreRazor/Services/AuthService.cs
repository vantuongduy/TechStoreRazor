using TechStoreRazor.Models;

namespace TechStoreRazor.Services;

public class AuthService
{
    private readonly SessionService _sessionService;

    public AuthService(SessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public void SignIn(TaiKhoan tk)
    {
        _sessionService.Set("USER_LOGIN", tk);
    }

    public TaiKhoan? GetCurrentUser()
    {
        return _sessionService.Get<TaiKhoan>("USER_LOGIN");
    }

    public bool IsAdmin()
    {
        var user = GetCurrentUser();
        return user != null && user.VaiTro == "ADMIN";
    }

    public void SignOut()
    {
        _sessionService.Remove("USER_LOGIN");
    }
}