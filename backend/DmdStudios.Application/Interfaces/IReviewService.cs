using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Reviews;

namespace DmdStudios.Application.Interfaces;

public interface IReviewService
{
    Task<PagedResult<PublicReviewDto>> GetProductReviewsAsync(
        int productId,
        ReviewQueryParams query,
        CancellationToken cancellationToken = default);

    Task<ReviewSummaryDto> GetProductSummaryAsync(
        int productId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ReviewDto>> GetMyReviewsAsync(
        Guid userId,
        ReviewQueryParams query,
        CancellationToken cancellationToken = default);

    Task<ReviewDto> GetMyReviewByIdAsync(
        Guid userId,
        int reviewId,
        CancellationToken cancellationToken = default);

    Task<ReviewDto> CreateAsync(
        Guid userId,
        CreateReviewRequest request,
        CancellationToken cancellationToken = default);

    Task<ReviewDto> UpdateAsync(
        Guid userId,
        int reviewId,
        UpdateReviewRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid userId,
        int reviewId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<ReviewDto>> GetAllAsync(
        ReviewQueryParams query,
        CancellationToken cancellationToken = default);

    Task<ReviewDto> GetByIdAsync(
        int reviewId,
        CancellationToken cancellationToken = default);

    Task<ReviewDto> UpdateApprovalAsync(
        int reviewId,
        UpdateReviewApprovalRequest request,
        CancellationToken cancellationToken = default);

    Task AdminDeleteAsync(
        int reviewId,
        CancellationToken cancellationToken = default);
}