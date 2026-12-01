using DmdStudios.Application.DTOs.Reviews;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/reviews")]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    // PUBLIC ENDPOINTS

    [HttpGet("product/{productId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductReviews(
        int productId,
        [FromQuery] ReviewQueryParams query,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetProductReviewsAsync(
            productId, query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("product/{productId:int}/summary")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProductSummary(
        int productId,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetProductSummaryAsync(
            productId, cancellationToken);

        return Ok(result);
    }

    // CUSTOMER ENDPOINTS

    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyReviews(
        [FromQuery] ReviewQueryParams query,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetMyReviewsAsync(
            GetCurrentUserId(), query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("my/{id:int}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyReviewById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetMyReviewByIdAsync(
            GetCurrentUserId(), id, cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Create(
        [FromBody] CreateReviewRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.CreateAsync(
            GetCurrentUserId(), request, cancellationToken);

        return CreatedAtAction(
            nameof(GetMyReviewById),
            new { id = result.Id },
            result);
    }

    [HttpPut("my/{id:int}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateReviewRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.UpdateAsync(
            GetCurrentUserId(), id, request, cancellationToken);

        return Ok(result);
    }

    [HttpDelete("my/{id:int}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _reviewService.DeleteAsync(
            GetCurrentUserId(), id, cancellationToken);

        return NoContent();
    }

    // ADMINISTRATION ENDPOINTS

    [HttpGet("admin")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAll(
        [FromQuery] ReviewQueryParams query,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetAllAsync(
            query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("admin/{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetByIdAsync(
            id, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("admin/{id:int}/approval")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> UpdateApproval(
        int id,
        [FromBody] UpdateReviewApprovalRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.UpdateApprovalAsync(
            id, request, cancellationToken);

        return Ok(result);
    }

    [HttpDelete("admin/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdminDelete(
        int id,
        CancellationToken cancellationToken)
    {
        await _reviewService.AdminDeleteAsync(
            id, cancellationToken);

        return NoContent();
    }

    // HELPERS

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirst("sub")?.Value;

        if (!Guid.TryParse(userId, out var id) ||
            id == Guid.Empty)
        {
            throw new DmdStudios.Application.Common.Exceptions
                .UnauthorizedException("Invalid user identity.");
        }

        return id;
    }
}