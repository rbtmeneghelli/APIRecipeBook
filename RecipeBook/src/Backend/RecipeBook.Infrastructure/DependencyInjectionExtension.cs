using Microsoft.Extensions.DependencyInjection;
using RecipeBook.Domain.Security.PasswordHashing;
using RecipeBook.Infrastructure.Security.PasswordHashing;

namespace RecipeBook.Infrastructure;

public static class DependencyInjectionExtension
{
    public static void AddIntrastructure(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher, Argon2PasswordHasher>();
    }
}
