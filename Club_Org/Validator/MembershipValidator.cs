using Club_Org.Models;
using Club_Org.Service;
using FluentValidation;

namespace Club_Org.Validator
{
    public class MembershipValidator : AbstractValidator<Membership>
    {
        private readonly UserService _userService;
        private readonly ClubService _clubService;

        public MembershipValidator(UserService userService, ClubService clubService)
        {
            _userService = userService;
            _clubService = clubService;

            RuleFor(m => m.UserId)
                .NotEmpty().WithMessage("UserId is required")
                .MustAsync(ExistsUserAsync).WithMessage("User not found");

            RuleFor(m => m.Id)
                .NotEmpty().WithMessage("ClubId is required")
                .MustAsync(ExistsClubAsync).WithMessage("Club not found");
        }

        private async Task<bool> ExistsUserAsync(Guid userId, CancellationToken ct)
        {
            var user = await _userService.GetByIdAsync(userId);
            return user != null;
        }

        private async Task<bool> ExistsClubAsync(Guid clubId, CancellationToken ct)
        {
            var club = await _clubService.GetByIdAsync(clubId);
            return club != null;
        }
    }
}

