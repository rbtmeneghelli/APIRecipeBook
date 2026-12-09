using RecipeBook.Application.UseCases.User.Mapping;
using RecipeBook.Communication.Requests;
using RecipeBook.Exception.ExceptionBase;

namespace RecipeBook.Application.UseCases.User.Register;

public class RegisterUserAccountUseCase
{
    public void Execute(RequestRegisterUserAccount request)
    {
        ValidateAndThrowOnFailures(request);
        var user = request.AdaptRequestToEntity();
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