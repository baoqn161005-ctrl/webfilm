using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using webfilm.Controllers;
using webfilm.Services.Interfaces;

namespace webfilm.Controllers.Api;

public class ReviewsController : AppController
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> PostReview(int movieId, int rating, string content)
    {
        var result = await _reviewService.SubmitReviewAsync(movieId, rating, content);
        return result.Success ? SuccessJson(result.Message) : ErrorJson(result.Message);
    }
}
