namespace webfilm.Services.Interfaces;

public interface IReviewService
{
    Task<ReviewSubmissionResult> SubmitReviewAsync(int movieId, int rating, string content);
}

public record ReviewSubmissionResult(bool Success, string Message);
