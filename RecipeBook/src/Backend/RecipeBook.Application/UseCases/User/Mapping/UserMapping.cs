using RecipeBook.Communication.Requests;

namespace RecipeBook.Application.UseCases.User.Mapping;

/// <summary>
/// Bibliotecas que fazem esse processo de mapeamento. (Automapper ou Mapster)
/// </summary>
public static class UserMapping
{
    public static Domain.Entities.User AdaptRequestToEntity(this RequestRegisterUserAccount request)
    {
        return new Domain.Entities.User
        {
            Email = request.Email,
            Name = request.Name,
            Password = request.Password,
        };
    }
}