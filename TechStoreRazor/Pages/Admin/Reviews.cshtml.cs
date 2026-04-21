using Microsoft.AspNetCore.Mvc.RazorPages;
using TechStoreRazor.Data;
using TechStoreRazor.Models;

namespace TechStoreRazor.Pages.Admin;

public class ReviewsModel : PageModel
{
    private readonly ReviewRepository _reviewRepository;

    public List<DanhGia> Items { get; set; } = new();

    public ReviewsModel(ReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    public void OnGet()
    {
        Items = _reviewRepository.GetAll();
    }
}