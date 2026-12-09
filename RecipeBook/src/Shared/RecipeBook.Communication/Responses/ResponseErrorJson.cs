namespace RecipeBook.Communication.Responses;

public record ResponseErrorJson
{
    public IEnumerable<string> Errors { get; private set; }

    public ResponseErrorJson(IEnumerable<string> errorMessages) => Errors = errorMessages;

    public ResponseErrorJson(string errorMessage) => Errors = [errorMessage];
}