
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Reviews;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Core.Enums;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _context;

    private readonly IValidator<CreateReviewRequest> _createValidator;
    private readonly IValidator<UpdateReviewRequest> _updateValidator;
    private readonly IValidator<ReviewQueryParams> _queryValidator;
    private readonly IValidator<UpdateReviewApprovalRequest> _approvalValidator;

    public ReviewService(
        ApplicationDbContext context,
        IValidator<CreateReviewRequest> createValidator,
        IValidator<UpdateReviewRequest> updateValidator,
        IValidator<ReviewQueryParams> queryValidator,
        IValidator<UpdateReviewApprovalRequest> approvalValidator)
    {
        _context = context;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _queryValidator = queryValidator;
        _approvalValidator = approvalValidator;
    }

    // PUBLIC REVIEWS

    public async Task<PagedResult<PublicReviewDto>> GetProductReviewsAsync(
        int productId,
        ReviewQueryParams query,
        CancellationToken cancellationToken = default)
    {
        await _queryValidator.ValidateAndThrowAsync(
            query, cancellationToken);

        await EnsurePublicProductAsync(productId, cancellationToken);

        var reviews = _context.Reviews
            .AsNoTracking()
            .Where(x => x.ProductId == productId && x.IsApproved);

        reviews = ApplyFilters(
            reviews, query, applyProductFilter: false,
            applyUserFilter: false, applyApprovalFilter: false);

        var totalCount = await reviews.CountAsync(cancellationToken);

        var offset = (long)(query.PageNumber - 1) * query.PageSize;

        var items = new List<PublicReviewDto>();

        if (offset < totalCount)
        {
            var page = ApplySorting(reviews, query.SortBy)
                .Skip((int)offset)
                .Take(query.PageSize);

            var rows = await (
                from review in page
                join user in _context.Users.AsNoTracking()
                    on review.UserId equals user.Id
                select new
                {
                    review.Id,
                    review.ProductId,
                    user.FirstName,
                    user.LastName,
                    review.Rating,
                    review.Comment,
                    review.CreatedAt,
                    review.UpdatedAt
                })
                .ToListAsync(cancellationToken);

            items = rows.Select(x => new PublicReviewDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                AuthorName = FormatAuthorName(x.FirstName, x.LastName),
                Rating = x.Rating,
                Comment = x.Comment,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            }).ToList();
        }

        return new PagedResult<PublicReviewDto>
        {
            Items = items,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ReviewSummaryDto> GetProductSummaryAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        await EnsurePublicProductAsync(productId, cancellationToken);

        var ratings = await _context.Reviews
            .AsNoTracking()
            .Where(x => x.ProductId == productId && x.IsApproved)
            .GroupBy(x => x.Rating)
            .Select(g => new
            {
                Rating = g.Key,
                Count = g.Count()
            })
            .ToListAsync(cancellationToken);

        var totalReviews = ratings.Sum(x => x.Count);

        var averageRating = totalReviews == 0
            ? 0
            : Math.Round(
                ratings.Sum(x => (double)x.Rating * x.Count)
                    / totalReviews,
                1,
                MidpointRounding.AwayFromZero);

        return new ReviewSummaryDto
        {
            ProductId = productId,
            AverageRating = averageRating,
            TotalReviews = totalReviews,
            FiveStarCount = ratings
                .Where(x => x.Rating == 5).Sum(x => x.Count),
            FourStarCount = ratings
                .Where(x => x.Rating == 4).Sum(x => x.Count),
            ThreeStarCount = ratings
                .Where(x => x.Rating == 3).Sum(x => x.Count),
            TwoStarCount = ratings
                .Where(x => x.Rating == 2).Sum(x => x.Count),
            OneStarCount = ratings
                .Where(x => x.Rating == 1).Sum(x => x.Count)
        };
    }

    // CUSTOMER REVIEWS

    public async Task<PagedResult<ReviewDto>> GetMyReviewsAsync(
        Guid userId,
        ReviewQueryParams query,
        CancellationToken cancellationToken = default)
    {
        await _queryValidator.ValidateAndThrowAsync(
            query, cancellationToken);

        var reviews = _context.Reviews
            .AsNoTracking()
            .Where(x => x.UserId == userId);

        reviews = ApplyFilters(
            reviews, query, applyUserFilter: false);

        return await BuildPagedResultAsync(
            reviews, query, cancellationToken);
    }

    public async Task<ReviewDto> GetMyReviewByIdAsync(
        Guid userId,
        int reviewId,
        CancellationToken cancellationToken = default)
    {
        var review = await ProjectReviews(
                _context.Reviews.AsNoTracking()
                    .Where(x => x.Id == reviewId && x.UserId == userId))
            .SingleOrDefaultAsync(cancellationToken);

        return review
            ?? throw new NotFoundException("Review", reviewId);
    }

    public async Task<ReviewDto> CreateAsync(
        Guid userId,
        CreateReviewRequest request,
        CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockUserAsync(userId, cancellationToken);

        var productExists = await _context.Products
            .AnyAsync(x => x.Id == request.ProductId, cancellationToken);

        if (!productExists)
        {
            throw new NotFoundException("Product", request.ProductId);
        }

        var alreadyReviewed = await _context.Reviews.AnyAsync(
            x => x.UserId == userId &&
                 x.ProductId == request.ProductId,
            cancellationToken);

        if (alreadyReviewed)
        {
            throw new ConflictException(
                "You have already reviewed this product.");
        }

        var hasDeliveredOrder = await (
            from order in _context.Orders
            join item in _context.OrderItems
                on order.Id equals item.OrderId
            where order.UserId == userId
                && order.Status == OrderStatus.Delivered
                && item.ProductId == request.ProductId
            select item.Id)
            .AnyAsync(cancellationToken);

        if (!hasDeliveredOrder)
        {
            throw new ForbiddenException(
                "You can only review products from delivered orders.");
        }

        var review = new Review
        {
            ProductId = request.ProductId,
            UserId = userId,
            Rating = request.Rating,
            Comment = NormalizeComment(request.Comment),
            IsApproved = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);

        await _context.SaveChangesAsync(cancellationToken);

        var result = await GetByIdAsync(
            review.Id, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    public async Task<ReviewDto> UpdateAsync(
        Guid userId,
        int reviewId,
        UpdateReviewRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockUserAsync(userId, cancellationToken);

        var review = await LockReviewAsync(
            reviewId, cancellationToken);

        if (review.UserId != userId)
        {
            throw new NotFoundException("Review", reviewId);
        }

        review.Rating = request.Rating;
        review.Comment = NormalizeComment(request.Comment);
        review.IsApproved = false;
        review.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        var result = await GetByIdAsync(
            reviewId, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    public async Task DeleteAsync(
        Guid userId,
        int reviewId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockUserAsync(userId, cancellationToken);

        var review = await LockReviewAsync(
            reviewId, cancellationToken);

        if (review.UserId != userId)
        {
            throw new NotFoundException("Review", reviewId);
        }

        _context.Reviews.Remove(review);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    // ADMINISTRATION

    public async Task<PagedResult<ReviewDto>> GetAllAsync(
        ReviewQueryParams query,
        CancellationToken cancellationToken = default)
    {
        await _queryValidator.ValidateAndThrowAsync(
            query, cancellationToken);

        var reviews = ApplyFilters(
            _context.Reviews.AsNoTracking(), query);

        return await BuildPagedResultAsync(
            reviews, query, cancellationToken);
    }

    public async Task<ReviewDto> GetByIdAsync(
        int reviewId,
        CancellationToken cancellationToken = default)
    {
        var review = await ProjectReviews(
                _context.Reviews.AsNoTracking()
                    .Where(x => x.Id == reviewId))
            .SingleOrDefaultAsync(cancellationToken);

        return review
            ?? throw new NotFoundException("Review", reviewId);
    }

    public async Task<ReviewDto> UpdateApprovalAsync(
        int reviewId,
        UpdateReviewApprovalRequest request,
        CancellationToken cancellationToken = default)
    {
        await _approvalValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var review = await LockReviewAsync(
            reviewId, cancellationToken);

        if (review.IsApproved != request.IsApproved!.Value)
        {
            review.IsApproved = request.IsApproved.Value;
            review.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
        }

        var result = await GetByIdAsync(
            reviewId, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    public async Task AdminDeleteAsync(
        int reviewId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var review = await LockReviewAsync(
            reviewId, cancellationToken);

        _context.Reviews.Remove(review);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    // FILTERING

    private static IQueryable<Review> ApplyFilters(
        IQueryable<Review> reviews,
        ReviewQueryParams query,
        bool applyProductFilter = true,
        bool applyUserFilter = true,
        bool applyApprovalFilter = true)
    {
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim()
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");

            var pattern = $"%{search}%";

            reviews = reviews.Where(x =>
                x.Comment != null &&
                EF.Functions.ILike(x.Comment, pattern, "\\"));
        }

        if (applyProductFilter && query.ProductId.HasValue)
        {
            reviews = reviews.Where(
                x => x.ProductId == query.ProductId.Value);
        }

        if (applyUserFilter && query.UserId.HasValue)
        {
            reviews = reviews.Where(
                x => x.UserId == query.UserId.Value);
        }

        if (query.Rating.HasValue)
        {
            reviews = reviews.Where(
                x => x.Rating == query.Rating.Value);
        }

        if (applyApprovalFilter && query.IsApproved.HasValue)
        {
            reviews = reviews.Where(
                x => x.IsApproved == query.IsApproved.Value);
        }

        if (query.FromDate.HasValue)
        {
            var fromDate = NormalizeUtc(query.FromDate.Value);

            reviews = reviews.Where(x => x.CreatedAt >= fromDate);
        }

        if (query.ToDate.HasValue)
        {
            var toDate = NormalizeUtc(query.ToDate.Value);

            reviews = reviews.Where(x => x.CreatedAt <= toDate);
        }

        return reviews;
    }

    // SORTING

    private static IOrderedQueryable<Review> ApplySorting(
        IQueryable<Review> reviews,
        string sortBy)
    {
        return sortBy.ToLowerInvariant() switch
        {
            "oldest" => reviews
                .OrderBy(x => x.CreatedAt)
                .ThenBy(x => x.Id),

            "rating_asc" => reviews
                .OrderBy(x => x.Rating)
                .ThenByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id),

            "rating_desc" => reviews
                .OrderByDescending(x => x.Rating)
                .ThenByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id),

            _ => reviews
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
        };
    }

    // PAGINATION

    private async Task<PagedResult<ReviewDto>> BuildPagedResultAsync(
        IQueryable<Review> reviews,
        ReviewQueryParams query,
        CancellationToken cancellationToken)
    {
        var totalCount = await reviews.CountAsync(cancellationToken);

        var offset = (long)(query.PageNumber - 1) * query.PageSize;

        var items = new List<ReviewDto>();

        if (offset < totalCount)
        {
            var page = ApplySorting(reviews, query.SortBy)
                .Skip((int)offset)
                .Take(query.PageSize);

            items = await ProjectReviews(page)
                .ToListAsync(cancellationToken);
        }

        return new PagedResult<ReviewDto>
        {
            Items = items,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    // DTO PROJECTION

    private IQueryable<ReviewDto> ProjectReviews(
        IQueryable<Review> reviews)
    {
        return
            from review in reviews
            join product in _context.Products.AsNoTracking()
                on review.ProductId equals product.Id
            join user in _context.Users.AsNoTracking()
                on review.UserId equals user.Id
            select new ReviewDto
            {
                Id = review.Id,
                ProductId = review.ProductId,
                ProductName = product.Name,
                UserId = review.UserId,
                UserName = user.FirstName + " " + user.LastName,
                Rating = review.Rating,
                Comment = review.Comment,
                IsApproved = review.IsApproved,
                CreatedAt = review.CreatedAt,
                UpdatedAt = review.UpdatedAt
            };
    }

    // PRODUCT VISIBILITY

    private async Task EnsurePublicProductAsync(
        int productId,
        CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.Id == productId && x.IsActive,
                cancellationToken);

        if (product == null)
        {
            throw new NotFoundException("Product", productId);
        }

        int? categoryId = product.CategoryId;

        var visited = new HashSet<int>();

        while (categoryId.HasValue)
        {
            if (!visited.Add(categoryId.Value))
            {
                throw new NotFoundException("Product", productId);
            }

            var category = await _context.Categories
                .AsNoTracking()
                .SingleOrDefaultAsync(
                    x => x.Id == categoryId.Value,
                    cancellationToken);

            if (category == null || !category.IsActive)
            {
                throw new NotFoundException("Product", productId);
            }

            categoryId = category.ParentId;
        }
    }

    // DATABASE LOCKING

    private async Task LockUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        if (_context.Database.CurrentTransaction == null)
        {
            throw new InvalidOperationException(
                "An active transaction is required.");
        }

        var users = await _context.Users
            .FromSqlInterpolated(
                $@"SELECT * FROM ""AspNetUsers""
                   WHERE ""Id"" = {userId}
                   FOR UPDATE")
            .AsTracking()
            .ToListAsync(cancellationToken);

        var user = users.SingleOrDefault();

        if (user == null || !user.IsActive)
        {
            throw new UnauthorizedException(
                "User account is unavailable.");
        }
    }

    private async Task<Review> LockReviewAsync(
        int reviewId,
        CancellationToken cancellationToken)
    {
        if (_context.Database.CurrentTransaction == null)
        {
            throw new InvalidOperationException(
                "An active transaction is required.");
        }

        var reviews = await _context.Reviews
            .FromSqlInterpolated(
                $@"SELECT * FROM ""Reviews""
                   WHERE ""Id"" = {reviewId}
                   FOR UPDATE")
            .AsTracking()
            .ToListAsync(cancellationToken);

        return reviews.SingleOrDefault()
            ?? throw new NotFoundException("Review", reviewId);
    }

    // HELPERS

    private static string? NormalizeComment(string? comment)
    {
        return string.IsNullOrWhiteSpace(comment)
            ? null
            : comment.Trim();
    }

    private static string FormatAuthorName(
        string firstName,
        string lastName)
    {
        firstName = firstName.Trim();
        lastName = lastName.Trim();

        if (string.IsNullOrWhiteSpace(firstName))
        {
            firstName = "Customer";
        }

        return string.IsNullOrWhiteSpace(lastName)
            ? firstName
            : $"{firstName} {lastName[0]}.";
    }

    private static DateTime NormalizeUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
