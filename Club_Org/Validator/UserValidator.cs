using Club_Org.Models;
using FluentValidation;

namespace Club_Org.Validator
{
    public class UserValidator : AbstractValidator<User>
    {
        public UserValidator()
        {
            RuleFor(u => u.FullName)
                .NotEmpty().WithMessage("Повне ім'я обов'язкове")
                .MinimumLength(2);
            RuleFor(u => u.Email)
                .NotEmpty().WithMessage("Емейл обов'язковий")
                .EmailAddress().WithMessage("Емейл має бути коректний")
                .Matches(@"^[\w\.\-]+@([\w\-]+\.)+[a-zA-Z]{2,}$").WithMessage("Формат емейлу некоректний");
            RuleFor(u => u.Phone)
                .Matches(@"^\+?[0-9\s\-]{7,20}$").When(u => !string.IsNullOrWhiteSpace(u.Phone))
                .WithMessage("Номер телефону має бути чисельним і включати + пробіл і від 7 до 20 символів");
        }
    }
}
