using FluentValidation;
using RecipeBook.Communication.Requests;
using RecipeBook.Exception;

namespace RecipeBook.Application.UseCases.User.Register;

public class RegisterUserAccountValidator : AbstractValidator<RequestRegisterUserAccount>
{
    public RegisterUserAccountValidator()
    {
        RuleFor(user => user.Name)
        .NotEmpty()
        .WithMessage(ResourceMessagesException.VALIDATION_NAME_REQUIRED);

        RuleFor(user => user.Email)
        .NotEmpty()
        .WithMessage(ResourceMessagesException.VALIDATION_EMAIL_REQUIRED);

        RuleFor(user => user.Name)
        .NotEmpty()
        .WithMessage("A senha não pode ser vazio");

        When(user => !string.IsNullOrWhiteSpace(user.Email), () =>
        {
            RuleFor(user => user.Email).EmailAddress().WithMessage("O email deve ser valido");
        });
    }
}
