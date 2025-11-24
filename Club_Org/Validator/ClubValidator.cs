using Club_Org.Models;
using FluentValidation;
namespace Club_Org.Validator
{
    public class ClubValidator : AbstractValidator<Club>
    {
        public ClubValidator()
        {
            RuleFor(c => c.Title)
                .NotEmpty().WithMessage("Title is required")
                .MinimumLength(3).WithMessage("Title must be at least 3 characters")
                .MaximumLength(100);

            RuleFor(c => c.Description)
                .MaximumLength(500);

            RuleFor(c => c.MaxMembers)
                .InclusiveBetween(1, 1000).WithMessage("MaxMembers must be between 1 and 1000");
        }
    }
}
