using Konscious.Security.Cryptography;
using RecipeBook.Domain.Security.PasswordHashing;
using System.Text;

namespace RecipeBook.Infrastructure.Security.PasswordHashing;

public class Argon2PasswordHasher : IPasswordHasher
{
    public string HashPassword(string password)
    {
        var passwordBytes = Encoding.UTF8.GetBytes(password);
        var hashAlgorithm = new Argon2id(passwordBytes)
        {

        };
    }

    public bool verifyPassword(string password, string passwordHash)
    {
        throw new NotImplementedException();
    }
}
