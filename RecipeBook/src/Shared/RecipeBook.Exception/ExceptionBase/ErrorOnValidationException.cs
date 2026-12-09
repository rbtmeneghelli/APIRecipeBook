namespace RecipeBook.Exception.ExceptionBase;

public sealed class ErrorOnValidationException : RecipeBookException
{
    private readonly IEnumerable<string> _errors;

    public ErrorOnValidationException(List<string> errorMessages)
    {
        _errors = errorMessages;
    }

    public IEnumerable<string> GetErrorMessages() => _errors;
}
