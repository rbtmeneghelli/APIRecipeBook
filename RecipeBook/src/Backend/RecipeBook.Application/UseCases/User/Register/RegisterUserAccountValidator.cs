using FluentValidation;
using RecipeBook.Communication.Requests;

namespace RecipeBook.Application.UseCases.User.Register;

public class RegisterUserAccountValidator : AbstractValidator<RequestRegisterUserAccount>
{
    public RegisterUserAccountValidator()
    {
        RuleFor(user => user.Name)
        .NotEmpty()
        .WithMessage("O nome não pode ser vazio");

        RuleFor(user => user.Email)
        .NotEmpty()
        .WithMessage("O email não pode ser vazio");

        RuleFor(user => user.Name)
        .NotEmpty()
        .WithMessage("A senha não pode ser vazio");

        When(user => !string.IsNullOrWhiteSpace(user.Email), () =>
        {
            RuleFor(user => user.Email).EmailAddress().WithMessage("O email deve ser valido");
        });
    }
}
