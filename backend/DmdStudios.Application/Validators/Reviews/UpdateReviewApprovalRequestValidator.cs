using DmdStudios.Application.DTOs.Reviews;
using FluentValidation;

namespace DmdStudios.Application.Validators.Reviews;

public class UpdateReviewApprovalRequestValidator
    : AbstractValidator<UpdateReviewApprovalRequest>
{
    public UpdateReviewApprovalRequestValidator()
    {
        RuleFor(x => x.IsApproved)
            .NotNull()
            .WithMessage("IsApproved is required.");
    }
}