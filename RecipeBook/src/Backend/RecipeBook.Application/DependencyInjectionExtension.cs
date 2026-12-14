using Microsoft.Extensions.DependencyInjection;
using RecipeBook.Application.UseCases.User.Register;

namespace RecipeBook.Application;

public static class DependencyInjectionExtension
{
    public static void AddAplication(this IServiceCollection services)
    {
        services.AddScoped<IRegisterUserAccountUseCase, RegisterUserAccountUseCase>();
    }
}
