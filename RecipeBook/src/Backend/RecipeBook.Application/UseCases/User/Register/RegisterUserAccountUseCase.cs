using RecipeBook.Application.UseCases.User.Mapping;
using RecipeBook.Communication.Requests;
using RecipeBook.Domain.Security.PasswordHashing;
using RecipeBook.Exception.ExceptionBase;

namespace RecipeBook.Application.UseCases.User.Register;

public sealed class RegisterUserAccountUseCase : IRegisterUserAccountUseCase
{
    private readonly IPasswordHasher _passwordHasher;

    public RegisterUserAccountUseCase(IPasswordHasher passwordHasher)
    {
        _passwordHasher = passwordHasher;
    }

    public void Execute(RequestRegisterUserAccount request)
    {
        ValidateAndThrowOnFailures(request);
        var user = request.AdaptRequestToEntity();
        user.Password = _passwordHasher.HashPassword(user.Password);
    }

    private void ValidateAndThrowOnFailures(RequestRegisterUserAccount request)
    {
        var validator = new RegisterUserAccountValidator();
        var result = validator.Validate(request);

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(error => error.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorMessages);
        }
    }
}