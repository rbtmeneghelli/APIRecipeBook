namespace RecipeBook.Domain.Security.PasswordHashing;

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool verifyPassword(string password, string passwordHash);
}
