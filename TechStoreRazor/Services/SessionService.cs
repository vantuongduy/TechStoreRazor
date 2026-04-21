using TechStoreRazor.Helpers;

namespace TechStoreRazor.Services;

public class SessionService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public SessionService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public ISession Session => _httpContextAccessor.HttpContext!.Session;

    public void Set<T>(string key, T value) => Session.SetObject(key, value);

    public T? Get<T>(string key) => Session.GetObject<T>(key);

    public void Remove(string key) => Session.Remove(key);
}