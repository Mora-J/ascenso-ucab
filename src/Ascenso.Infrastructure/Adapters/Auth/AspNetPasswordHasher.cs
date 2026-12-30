using Ascenso.Application.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace Ascenso.Infrastructure.Adapters.Auth;

public sealed class AspNetPasswordHasher : IPasswordHasher
{
    private static readonly object DummyUser = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string plainPassword)
        => _hasher.HashPassword(DummyUser, plainPassword);

    public bool Verify(string plainPassword, string passwordHash)
    {
        if (string.IsNullOrEmpty(plainPassword) || string.IsNullOrEmpty(passwordHash))
        {
            return false;
        }

        var result = _hasher.VerifyHashedPassword(DummyUser, passwordHash, plainPassword);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
