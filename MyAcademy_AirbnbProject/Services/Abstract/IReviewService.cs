using MyAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MyAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);
        Task DeleteReviewAsync(string id);
        Task<GetByIdReviewDto> GetByIdReviewAsync(string id);
        Task<double> GetAverageRatingAsync();
        Task<long> GetTotalReviewCountAsync();
        Task<long> GetPublishedReviewCountAsync();
        Task<long> GetLast30DaysReviewCountAsync();
        Task ApproveReviewAsync(string id);
        Task ChangeReviewVisibilityAsync(string id, bool isActive);

        Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUserAsync();
    }
}
