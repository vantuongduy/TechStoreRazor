using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages.Admin;

public class DashboardModel : PageModel
{
    private readonly DashboardRepository _dashboardRepository;

    public DashboardStats Stats { get; set; } = new();

    public DashboardModel(DashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public void OnGet()
    {
        Stats = _dashboardRepository.GetStats();
    }
}